using NationalArchives.Taxonomy.Common.DataObjects.OpenSearch;
using NationalArchives.Taxonomy.Common.Domain;

namespace NationalArchives.Taxonomy.Common.Mappers
{
    public class OpenSearchRecordAssetViewToInformationAssetViewWithScoreMapper : IMapper<OpenSearchRecordAssetView, InformationAssetViewWithScore>
    {
        public InformationAssetViewWithScore MapFrom(OpenSearchRecordAssetView input)
        {
            var baseMapper = new OpenSearchRecordAssetViewToInformationAssetViewMapper();
            InformationAssetView baseResult = baseMapper.MapFrom(input);
            InformationAssetViewWithScore result = new InformationAssetViewWithScore(baseResult);
            result.Score = input.Score ?? 0;

            return result;
        }
    }
}
