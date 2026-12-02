using NationalArchives.Taxonomy.Common.BusinessObjects;
using NationalArchives.Taxonomy.Common.DataObjects.Mongo;

namespace NationalArchives.Taxonomy.Common.Mappers
{
    public class CategoryFromMongoToCategoryMapper : IMapper<CategoryFromMongo, Category>
    {
        public Category MapFrom(CategoryFromMongo input)
        {
            var result = new Category()
            {
                 Id = input.CIAID,
                 Title = input.Title,
                 Query = input.QueryText,
                 Score = input.SC,
            };

            return result;
        }
    }
}
