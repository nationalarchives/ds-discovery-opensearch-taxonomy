using NationalArchives.Taxonomy.Common.DataObjects.OpenSearch;
using NationalArchives.Taxonomy.Common.Domain;

namespace NationalArchives.Taxonomy.Common.Mappers
{
    public class OpenSearchRecordAssetViewToInformationAssetViewMapper : IMapper<OpenSearchRecordAssetView, InformationAssetView>
    {
        public InformationAssetView MapFrom(OpenSearchRecordAssetView input)
        {
            var result = new InformationAssetView()
            {
                CoveringDates = input.COVERING_DATES,
                Description = input.DESCRIPTION,
                Title = input.TITLE,
                Source = input.SOURCE.ToString(),
                CatDocRef = input.CATALOGUE_REFERENCE,
                CorpBodys = input.CORPORATE_BODY,
                Person_FullName = input.PERSON_FULL_NAME,
                Place_Name = input.PLACE_NAME,
                Series = input.SERIES_CODE,
                Subjects = input.SUBJECT,
                DocReference = input.ID,
                NUM_START_DATE = input.NUM_START_DATE,
                NUM_END_DATE = input.NUM_END_DATE,
                ContextDescription = input.CONTEXT,
            };

            return result;
        }
    }
}
