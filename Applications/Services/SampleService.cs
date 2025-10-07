using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
using Common.Helpers.Models;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Services
{
    public class SampleService : ISampleService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IActivityLoggerService _activityLoggerService;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SampleService(IUnitOfWork unitOfWork, IMapper mapper, IActivityLoggerService activityLoggerService, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _activityLoggerService = activityLoggerService;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<Sample?> UpdateStatus(SampleDto sampleDto)
        {
            var userId = int.Parse(_httpContextAccessor.HttpContext?.User.GetUserId() ?? "0");
            var sample = _mapper.Map<Sample>(sampleDto);

            sample.ReceivedById = sample.IsReceived ? userId : null;
            sample.ReturnedById = sample.IsReturned ? userId : null;

            var updatedSample = await _unitOfWork.Sample.UpdateStatus(sample);

            await _unitOfWork.Save();

            await _activityLoggerService.LogInfoAsync("Sample/UpdateStatus", "Request Sample for testing (Received/Returned) has been updated.");

            return updatedSample;
        }

        public async Task<SampleDto?> Get(Guid sampleId)
        {
            var sample = await _unitOfWork.Sample.Get(s => s.SampleId == sampleId, includeProperties:"Product");

            if (sample == null)
            {
                return null;
            }

            return _mapper.Map<SampleDto>(sample);
        }

        public async Task<IEnumerable<SamplesList>> GetSamples(string category, string role, int? clientId, int userId)
        {
            return await _unitOfWork.Sample.GetSamples(category, role, clientId, userId);
        }
    }
}
