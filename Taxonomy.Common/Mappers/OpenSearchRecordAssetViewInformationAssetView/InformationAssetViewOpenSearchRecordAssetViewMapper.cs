using NationalArchives.Taxonomy.Common.DataObjects.OpenSearch;
using NationalArchives.Taxonomy.Common.Domain;
using System;

namespace NationalArchives.Taxonomy.Common.Mappers
{
    public class InformationAssetViewOpenSearchRecordAssetViewMapper : IMapper<InformationAssetView, OpenSearchRecordAssetView>
    {
        public OpenSearchRecordAssetView MapFrom(InformationAssetView input)
        {
            var result = new OpenSearchRecordAssetView()
            {
                COVERING_DATES = input.CoveringDates,
                DESCRIPTION = input.Description,
                TITLE = input.Title,
                SOURCE = Convert.ToInt32(input.Source),
                CATALOGUE_REFERENCE = input.CatDocRef,
                CORPORATE_BODY = input.CorpBodys,
                PERSON_FULL_NAME = input.Person_FullName,
                PLACE_NAME = input.Place_Name,
                SERIES_CODE = input.Series,
                SUBJECT = input.Subjects,
                ID = input.DocReference,
                NUM_START_DATE = input.NUM_START_DATE,
                NUM_END_DATE = input.NUM_END_DATE,
                CONTEXT = input.ContextDescription,
            };

            return result;
        }
    }
}
