using AutoMapper;
using ProjectIdeasMini.Data.Services.Dtos;
using ProjectIdeasMini.Web.Models.ProjectIdeas;

namespace ProjectIdeasMini.Web.Mappings
{
    // Профилът познава и Web ViewModel-а, и DTO-то, затова е в Web проекта.
    public class ProjectIdeaProfile : Profile
    {
        public ProjectIdeaProfile()
        {
            CreateMap<ProjectIdeaCreateViewModel, ProjectIdeaCreateDto>()
                .ReverseMap();
        }
    }
}
