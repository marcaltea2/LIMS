using Applications.DTOs;
using AutoMapper;
using Common.Helpers.Models;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<User, UserDto>().ReverseMap();
            CreateMap<Role, RoleDto>().ReverseMap();
            CreateMap<Log, LogDto>().ReverseMap();
            CreateMap<Client, ClientDto>().ReverseMap();
            CreateMap<LabLocation, LabLocationDto>().ReverseMap();
            CreateMap<Product, ProductDto>().ReverseMap();
            CreateMap<ProductType, ProductTypeDto>().ReverseMap();
            CreateMap<ChainOfCustody, ChainOfCustodyDto>().ReverseMap();
            CreateMap<Sample, SampleDto>().ReverseMap();
            CreateMap<SampleStatus, SampleStatusDto>().ReverseMap();
            CreateMap<LaboratoryTest, LaboratoryTestDto>().ReverseMap();
            CreateMap<TestResult, TestResultDto>().ReverseMap();
            CreateMap<InventoryItemCategory, InventoryItemCategoryDto>().ReverseMap();
            CreateMap<InventoryItem, InventoryItemDto>().ReverseMap();
            CreateMap<InventoryTransaction, InventoryTransactionDto>().ReverseMap();
            CreateMap<EquipmentStatus, EquipmentStatusDto>().ReverseMap();
            CreateMap<Equipment, EquipmentDto>().ReverseMap();
            CreateMap<Calibration, CalibrationDto>().ReverseMap();
            CreateMap<TestProperty, TestPropertyDto>().ReverseMap();
            CreateMap<ProductTypeTemplate, ProductTypeTemplateDto>().ReverseMap();
            CreateMap<RequiredTest, RequiredTestDto>().ReverseMap();
            CreateMap<ApproversImages, ApproversImagesDto>().ReverseMap();
            CreateMap<UserImages, UserImagesDto>().ReverseMap();
            CreateMap<UnitOfMeasure, UnitOfMeasureDto>().ReverseMap();
            CreateMap<TestPropertyCategory, TestPropertyCategoryDto>().ReverseMap();
            CreateMap<TestPropertyMethod, TestPropertyMethodDto>().ReverseMap();
            CreateMap<SampleHistory, SampleHistoryDto>().ReverseMap();

        }
    }
}
