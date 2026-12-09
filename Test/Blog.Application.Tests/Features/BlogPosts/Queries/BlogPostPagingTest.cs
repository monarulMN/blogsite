using BlogSite.Domain.Entities;
using BlogSite.Domain.Enums;
using BlogSite.Infrastructure.Data;
using BlogSite.Infrastructure.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using NUnit.Framework;
using Shouldly;

namespace Blog.Application.Tests.Features.BlogPosts.Queries;

public class BlogPostPagingTest
{
    [Test]
    public async Task GetPublicBlogPostAsync_WithMoreRowsThanPageSize_ReturnsPageAndHasMore()
    {
        // Arrange
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new ApplicationDbContext(options);

        var blogSite = new Blogsite
        {
            Id = Guid.NewGuid(),
            Name = "Test blog",
            Description = "Test description",
            Slug = "test-blog-" + Guid.NewGuid().ToString("N"),
            AuthorId = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
        context.BlogShareSites.Add(blogSite);

        for (var i = 1; i <= 3; i++)
        {
            context.BlogPosts.Add(new BlogPost
            {
                Id = Guid.NewGuid(),
                Title = $"Post {i}",
                Body = "Body",
                ThumbnailPath = "thumb.jpg",
                PostStatus = BlogStatus.Publish,
                Status = Status.Active,
                CreatedAt = DateTime.UtcNow.AddDays(-i),
                UpdatedAt = DateTime.UtcNow,
                BlogsiteId = blogSite.Id,
                Blogsite = blogSite
            });
        }
        await context.SaveChangesAsync();

        var repository = new BlogPostRepository(context);

        // Act
        var (posts, hasMore) = await repository.GetPublicBlogPostAsync(1, 2, CancellationToken.None);

        // Assert
        posts.Count.ShouldBe(2);
        hasMore.ShouldBeTrue();

        var (lastPage, hasMoreOnLastPage) = await repository.GetPublicBlogPostAsync(2, 2, CancellationToken.None);
        lastPage.Count.ShouldBe(1);
        hasMoreOnLastPage.ShouldBeFalse();
    }
}
