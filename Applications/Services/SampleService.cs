using Applications.DTOs;
using Applications.Interfaces;
using AutoMapper;
using Domain.Entities;
using Domain.Interfaces;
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

        public SampleService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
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
