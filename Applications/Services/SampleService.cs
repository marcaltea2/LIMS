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

        public async Task<SampleDto?> Get(Expression<Func<Sample, bool>> filter)
        {
            var sample = await _unitOfWork.Sample.GetSample(filter);

            if (sample == null)
            {
                return null;
            }

            return _mapper.Map<SampleDto>(sample);
        }

        public async Task<IEnumerable<SampleDto>?> GetAll(Expression<Func<Sample, bool>>? filter = null)
        {
            var samples = await _unitOfWork.Sample.GetSamples(filter);

            if(samples == null)
            {
                return null;
            }

            return _mapper.Map<IEnumerable<SampleDto>>(samples);
        }
    }
}
