using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Common.Helpers;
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

        public async Task<SampleDto?> Get(Expression<Func<Sample, bool>> filter, bool isArchived = false)
        {
            var sample = await _unitOfWork.Sample.GetSample(filter, isArchived);

            if (sample == null)
            {
                return null;
            }

            return _mapper.Map<SampleDto>(sample);
        }

        public async Task<IEnumerable<SampleDto>?> GetAll(Expression<Func<Sample, bool>>? filter = null, bool isArchived = false)
        {
            var samples = await _unitOfWork.Sample.GetSamples(filter, isArchived);

            if(samples == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<SampleDto>>(samples);
        }

        public async Task<int> GetSamplesCount(Expression<Func<Sample, bool>>? filter = null, bool isArchived = false)
        {
            return await _unitOfWork.Sample.GetSamplesCount(filter, isArchived);
        }
    }
}
