using AutoMapper;
using GymManagement.Helpers;
using GymManagement.Models;
using GymManagement.ViewModels.TrainerViewModels;

namespace GymManagement.MappingProfiles;

public class TrainerProfile : Profile
{
    public TrainerProfile()
    {
        CreateMap<Trainer, TrainerViewModel>()
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender.ToString()))
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth.ToShortDateString()))
            .ForMember(d => d.Address, o => o.MapFrom(s =>
                $"{s.Address.BuildingNumber} - {s.Address.Street} - {s.Address.City}"))
            .ForMember(d => d.Specialty, o => o.MapFrom(s => s.Specialty.GetDisplayName()))
            .ForMember(d => d.HireDate, o => o.MapFrom(s => s.CreatedAt));

        CreateMap<Trainer, TrainerToUpdateViewModel>()
            .ForMember(d => d.BuildingNumber, o => o.MapFrom(s => s.Address.BuildingNumber))
            .ForMember(d => d.Street, o => o.MapFrom(s => s.Address.Street))
            .ForMember(d => d.City, o => o.MapFrom(s => s.Address.City));

        CreateMap<CreateTrainerViewModel, Trainer>()
            .ForMember(d => d.DateOfBirth, o => o.MapFrom(s => s.DateOfBirth!.Value))
            .ForMember(d => d.Gender, o => o.MapFrom(s => s.Gender!.Value))
            .ForMember(d => d.Specialty, o => o.MapFrom(s => s.Specialty!.Value))
            .ForMember(d => d.Address, o => o.MapFrom(s => new Address
            {
                BuildingNumber = s.BuildingNumber,
                Street = s.Street,
                City = s.City
            }));

        // Map onto the existing entity: keep the name, write the address fields in place
        CreateMap<TrainerToUpdateViewModel, Trainer>()
            .ForMember(d => d.Name, o => o.Ignore())
            .ForMember(d => d.Specialty, o => o.MapFrom(s => s.Specialty!.Value))
            .ForMember(d => d.Address, o => o.Ignore())
            .AfterMap((s, d) =>
            {
                d.Address.BuildingNumber = s.BuildingNumber;
                d.Address.Street = s.Street;
                d.Address.City = s.City;
            });
    }
}
