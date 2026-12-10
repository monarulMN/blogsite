using BlogSite.Application.Contracts;
using BlogSite.Application.Contracts.Repositories;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace BlogSite.Infrastructure.Data
{
    public class ApplicationUnitOfWork : UnitOfWork, IApplicationUnitOfWork
    {
        public IUserRepository UserRepository { get; set; }
        public IBlogSiteRepository BlogSiteRepository { get; set; }
        public ICategoryRepository CategoryRepository { get; private set; }
        public ITagRepository TagRepository { get; private set; }
        public IBlogPostRepository BlogPostRepository { get; private set; }

        private readonly ApplicationDbContext _dbContext;
        private ISqlUtility? _sqlUtility;

        public ISqlUtility SqlUtility => _sqlUtility ??= new SqlUtility(_dbContext.Database.GetDbConnection());

        public IMessageRepository MessageRepository { get; set; }
        public IReportRepository ReportRepository { get; set; }
        public ILibraryRepository LibraryRepository { get; set; }
        public ICommentRepository CommentRepository { get; set; }

        public ApplicationUnitOfWork(ApplicationDbContext dbContext,
            IUserRepository userRepository,
            IBlogSiteRepository blogSiteRepository,
            ICategoryRepository categoryRepository,
            ITagRepository tagRepository,
            IBlogPostRepository blogPostRepository,
            IMessageRepository messageRepository,
            IReportRepository reportRepository,
            ILibraryRepository libraryRepository,
            ICommentRepository commentRepository) : base(dbContext)
        {
            _dbContext = dbContext;
            UserRepository = userRepository;
            BlogSiteRepository = blogSiteRepository;
            CategoryRepository = categoryRepository;
            TagRepository = tagRepository;
            BlogPostRepository = blogPostRepository;
            MessageRepository = messageRepository;
            ReportRepository = reportRepository;
            LibraryRepository = libraryRepository;
            CommentRepository = commentRepository;
        }
    }
}
