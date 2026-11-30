namespace NationalArchives.Taxonomy.Common.Mappers
{
    public interface IMapper<in TSource,TTarget>
    {
        TTarget MapFrom(TSource input);
    }
}
