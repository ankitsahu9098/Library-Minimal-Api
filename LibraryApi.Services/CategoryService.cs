using Library.Persistence;
using LibraryApi.Core.Dtos;
using LibraryApi.Core.Requests;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks.Sources;


namespace LibraryApi.Services
{
    public sealed class CategoryService
    {
        private readonly AppDbContext _appDbContext;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(AppDbContext appDbContext, ILogger<CategoryService> logger)
        {
            _appDbContext = appDbContext ?? throw new ArgumentNullException(nameof(appDbContext));
            _logger = logger;
        }
        public IEnumerable<CategoryDto> GetCategoryList()
        {
            IList<CategoryDto> categories = _appDbContext.Category
                 .Select(category => new CategoryDto(category.Id, category.Name))
                 .ToArray();

            return new ReadOnlyCollection<CategoryDto>(categories);
        }

        public CategoryDto? CreateCategory(CreateCategoryRequest request)
        {
            try
            {
                Category? category = _appDbContext.Category.FirstOrDefault(s => s.Name == request.Name);

                if(category is not null)
                {
                
                        throw new ConflictException($"Category with name {request.Name} is alredy exist");
                
                }
                category = new Category { Name = request.Name };
                _appDbContext.Category.Add(category);
                _appDbContext.SaveChanges();
                return new CategoryDto(category.Id, category.Name);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "error while creating a category with name @{category}", request.Name);
            }
            return null;
        }
    } 
}
