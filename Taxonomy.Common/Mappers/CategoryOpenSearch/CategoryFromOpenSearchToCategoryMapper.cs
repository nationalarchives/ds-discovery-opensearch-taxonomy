using NationalArchives.Taxonomy.Common.BusinessObjects;
using NationalArchives.Taxonomy.Common.DataObjects.OpenSearch;

namespace NationalArchives.Taxonomy.Common.Mappers
{
    public class CategoryFromOpenSearchToCategoryMapper : IMapper<CategoryFromOpenSearch, Category>
    {
        public Category MapFrom(CategoryFromOpenSearch input)
        {
            var result = new Category()
            {
                 Id = input.ID,
                 Title = input.title,
                 Query = input.query_text,
                 Score = input.SC
            };

            return result;
        }
    }
}
