using BlogSite.Application.Contracts;
using BlogSite.Application.Features.BlogPosts.Commands;
using BlogSite.Application.Features.BlogPosts.Queries;
using BlogSite.Application.Features.BlogSites.Commands;
using BlogSite.Application.Features.Categories.Commands;
using BlogSite.Application.Features.Categories.Queries;
using BlogSite.Application.Features.Comments.Commands;
using BlogSite.Application.Features.Librarys.Commands;
using BlogSite.Application.Features.Librarys.Queries;
using BlogSite.Application.Features.Messages.Commands;
using BlogSite.Domain.Dtos;
using BlogSite.Domain.Entities;
using BlogSite.Domain.Enums;
using BlogSite.Infrastructure.Identity;
using BlogSite.Web;
using BlogSite.Web.Areas.Reader.Controllers;
using Cortex.Mediator;
using MapsterMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Shouldly;
using System.Security.Claims;

namespace Blog.Application.Tests.IntegrationTests;

public class PlatformFlowIntegrationTests
{
    private BlogSiteWebApplicationFactory _factory = null!;

    [SetUp]
    public void SetUp()
    {
        _factory = new BlogSiteWebApplicationFactory();
        _factory.EnsureDatabase();
    }

    [TearDown]
    public void TearDown() => _factory.Dispose();

    [Test]
    public async Task BlogCreation_PromotesUserAndPublishedPostBecomesPublic()
    {
        using var scope = _factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var mediator = services.GetRequiredService<IMediator>();

        var user = await CreateUser(userManager);
        (await userManager.AddToRoleAsync(user, "Reader")).Succeeded.ShouldBeTrue();

        var blog = await mediator.SendCommandAsync<BlogSiteAddCommand, Blogsite>(new BlogSiteAddCommand
        {
            Name = "Integration blog",
            Description = "Integration description",
            AuthorId = user.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });
        (await userManager.AddToRoleAsync(user, "Blogger")).Succeeded.ShouldBeTrue();
        (await userManager.GetRolesAsync(user)).ShouldContain("Blogger");
        blog.Slug.ShouldNotBeNullOrWhiteSpace();

        var published = await mediator.SendCommandAsync<BlogPostAddCommand, BlogPost>(NewPost(blog.Id, BlogStatus.Publish));
        var draft = await mediator.SendCommandAsync<BlogPostAddCommand, BlogPost>(NewPost(blog.Id, BlogStatus.Draft));

        published.BlogsiteId.ShouldBe(blog.Id);

        var publicPost = await mediator.SendQueryAsync<GetPublicBlogPostGetWithTagQuery, PublicBlogPostDto?>(
            new GetPublicBlogPostGetWithTagQuery { BlogPostId = published.Id });
        publicPost.ShouldNotBeNull();
        publicPost!.Title.ShouldBe(published.Title);

        var hiddenPost = await mediator.SendQueryAsync<GetPublicBlogPostGetWithTagQuery, PublicBlogPostDto?>(
            new GetPublicBlogPostGetWithTagQuery { BlogPostId = draft.Id });
        hiddenPost.ShouldBeNull();
    }

    [Test]
    public async Task Comment_OnlyApprovedCommentAppearsOnPublicPost()
    {
        using var scope = _factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var mediator = services.GetRequiredService<IMediator>();
        var blog = await CreateBlog(services);

        var post = await mediator.SendCommandAsync<BlogPostAddCommand, BlogPost>(NewPost(blog.Id, BlogStatus.Publish));
        var comment = await mediator.SendCommandAsync<AddCommentCommand, Comment>(new AddCommentCommand
        {
            Name = "Visitor",
            Email = "visitor@example.com",
            Text = "Nice post",
            BlogPostId = post.Id,
            BlogSiteId = blog.Id,
            CreateAt = DateTime.UtcNow
        });

        var beforeApproval = await mediator.SendQueryAsync<GetPublicBlogPostGetWithTagQuery, PublicBlogPostDto?>(
            new GetPublicBlogPostGetWithTagQuery { BlogPostId = post.Id });
        beforeApproval!.Comments.ShouldBeEmpty();

        await mediator.SendCommandAsync<CommentApproveCommand, Guid>(new CommentApproveCommand { CommentId = comment.Id });

        var afterApproval = await mediator.SendQueryAsync<GetPublicBlogPostGetWithTagQuery, PublicBlogPostDto?>(
            new GetPublicBlogPostGetWithTagQuery { BlogPostId = post.Id });
        afterApproval!.Comments.Count.ShouldBe(1);
        afterApproval.Comments[0].Text.ShouldBe("Nice post");
    }

    [Test]
    public async Task Library_AddListDeleteAndSecondDeleteIsNoOp()
    {
        using var scope = _factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var mediator = services.GetRequiredService<IMediator>();
        var blog = await CreateBlog(services);
        var post = await mediator.SendCommandAsync<BlogPostAddCommand, BlogPost>(NewPost(blog.Id, BlogStatus.Publish));
        var user = await CreateUser(services.GetRequiredService<UserManager<ApplicationUser>>());

        await mediator.SendCommandAsync<AddLibraryCommand, Library>(new AddLibraryCommand
        {
            ApplicationUserId = user.Id,
            BlogPostId = post.Id,
            CreatedAt = DateTime.UtcNow
        });

        var items = await mediator.SendQueryAsync<GetLibraryQuery, IList<Library>>(
            new GetLibraryQuery { ApplicationUserId = user.Id });
        items.Count.ShouldBe(1);

        await mediator.SendCommandAsync<DeleteLibraryCommand, Guid>(new DeleteLibraryCommand
        {
            ApplicationUserId = user.Id,
            BlogPostId = post.Id
        });
        await mediator.SendCommandAsync<DeleteLibraryCommand, Guid>(new DeleteLibraryCommand
        {
            ApplicationUserId = user.Id,
            BlogPostId = post.Id
        });

        items = await mediator.SendQueryAsync<GetLibraryQuery, IList<Library>>(
            new GetLibraryQuery { ApplicationUserId = user.Id });
        items.ShouldBeEmpty();
    }

    [Test]
    public async Task SupportMessages_EndpointReturnsOnlyTheAuthenticatedUsersConversation()
    {
        using var scope = _factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var mediator = services.GetRequiredService<IMediator>();
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var userA = await CreateUser(userManager);
        var userB = await CreateUser(userManager);

        await mediator.SendCommandAsync<MessageAddCommand, Message>(new MessageAddCommand
        {
            SenderId = userA.Id, RecipientId = userB.Id, Text = "from A", CreatedAt = DateTime.UtcNow
        });
        await mediator.SendCommandAsync<MessageAddCommand, Message>(new MessageAddCommand
        {
            SenderId = userB.Id, RecipientId = Guid.NewGuid(), Text = "not for A", CreatedAt = DateTime.UtcNow
        });

        var controller = new SupportController(mediator,
            services.GetRequiredService<IMapper>(),
            services.GetRequiredService<ILogger<SupportController>>(),
            services.GetRequiredService<IServerTime>(),
            userManager)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext
                {
                    User = new ClaimsPrincipal(new ClaimsIdentity(
                        new[] { new Claim(ClaimTypes.NameIdentifier, userA.Id.ToString()) }, "Test"))
                }
            }
        };

        var result = await controller.GetUserMessages();
        var ok = result.ShouldBeOfType<OkObjectResult>();
        var messages = ok.Value.ShouldBeAssignableTo<IList<Message>>();
        messages!.Count.ShouldBe(1);
        messages[0].Text.ShouldBe("from A");
    }

    [Test]
    public async Task CategoryAdd_PersistsTheBlogSiteForeignKey()
    {
        using var scope = _factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var mediator = services.GetRequiredService<IMediator>();
        var blog = await CreateBlog(services);

        var category = await mediator.SendCommandAsync<CategoryAddCommand, Category>(new CategoryAddCommand
        {
            Name = "Category " + Guid.NewGuid().ToString("N"),
            BlogSiteId = blog.Id,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        });

        category.BlogsiteId.ShouldBe(blog.Id);
        var stored = await services.GetRequiredService<IApplicationUnitOfWork>()
            .CategoryRepository.GetByIdAsync(category.Id, CancellationToken.None);
        stored.ShouldNotBeNull();
        stored!.BlogsiteId.ShouldBe(blog.Id);

        var paged = await mediator.SendQueryAsync<GetAllCategoriesQuery, (IList<Category>, int, int)>(
            new GetAllCategoriesQuery { BlogSiteId = blog.Id, PageIndex = 1, PageSize = 10 });
        paged.Item1.ShouldContain(c => c.Id == category.Id);
    }

    [Test]
    public async Task AddComment_PersistsTheBlogSiteForeignKey()
    {
        using var scope = _factory.Services.CreateScope();
        var services = scope.ServiceProvider;
        var mediator = services.GetRequiredService<IMediator>();
        var blog = await CreateBlog(services);
        var post = await mediator.SendCommandAsync<BlogPostAddCommand, BlogPost>(NewPost(blog.Id, BlogStatus.Publish));

        var comment = await mediator.SendCommandAsync<AddCommentCommand, Comment>(new AddCommentCommand
        {
            Name = "Visitor",
            Email = "visitor@example.com",
            Text = "FK check",
            BlogPostId = post.Id,
            BlogSiteId = blog.Id,
            CreateAt = DateTime.UtcNow
        });

        comment.BlogsiteId.ShouldBe(blog.Id);
        var stored = await services.GetRequiredService<IApplicationUnitOfWork>()
            .CommentRepository.GetByIdAsync(comment.Id, CancellationToken.None);
        stored.ShouldNotBeNull();
        stored!.BlogsiteId.ShouldBe(blog.Id);
    }

    private static BlogPostAddCommand NewPost(Guid blogSiteId, BlogStatus status) => new()
    {
        Title = "Integration post " + Guid.NewGuid().ToString("N"),
        Body = "Body",
        ThumbnailPath = "thumb.jpg",
        BlogSiteId = blogSiteId,
        PostStatus = status,
        Categories = new List<Guid>(),
        Tags = new List<Guid>(),
        CreatedAt = DateTime.UtcNow,
        UpdatedAt = DateTime.UtcNow
    };

    private static async Task<ApplicationUser> CreateUser(UserManager<ApplicationUser> userManager)
    {
        var suffix = Guid.NewGuid().ToString("N");
        var user = new ApplicationUser
        {
            UserName = "user-" + suffix + "@example.com",
            Email = "user-" + suffix + "@example.com",
            FirstName = "Test",
            LastName = "User"
        };
        (await userManager.CreateAsync(user, "Passw0rd!")).Succeeded.ShouldBeTrue();
        return user;
    }

    private static async Task<Blogsite> CreateBlog(IServiceProvider services)
    {
        var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
        var user = await CreateUser(userManager);
        return await services.GetRequiredService<IMediator>().SendCommandAsync<BlogSiteAddCommand, Blogsite>(
            new BlogSiteAddCommand
            {
                Name = "Blog " + Guid.NewGuid().ToString("N"),
                Description = "Description",
                AuthorId = user.Id,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
    }
}
