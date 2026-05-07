using Mapster;
using first.models.entity;
using first.models.Dtos;

namespace first.Config
{
    public static class MapsterConfig
    {
        public static void RegisterMappings()
        {
            TypeAdapterConfig<Department, DepartmentDto>
                .NewConfig()
                .Map(dest => dest.DeptName, src => src.Name)
                .Map(dest => dest.StudentNames, src => src.Students.Select(s => s.name))
                .Map(dest => dest.stdCount, src => src.Students.Count)
                .Map(dest => dest.msg, src => src.Students.Count > 1 ? "overloaded" : "normal");
        }
    }
}
