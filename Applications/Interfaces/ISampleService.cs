using Applications.DTOs;
using Common.Helpers.Models;
using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Applications.Interfaces
{
    public interface ISampleService
    {
        Task<SampleDto?> UpdateStatus(SampleDto sampleDto);
        Task<SampleDto?> Get(Guid sampleId);
        Task<SampleDto?> GetSample(Guid sampleId);
        Task<IEnumerable<SamplesList>> GetSamples(string category, string role, int? clientId, int userId);
        Task<SampleDto?> ResubmitSample(SampleDto sample);
        Task<ResultResponse> SendEmailSampleReturn(SampleDto sample);
        Task<ResultResponse> SendEmailSampleReceived(SampleDto sample);
        Task<ResultResponse> SendEmailSampleResubmitted(SampleDto sample);
    }
}
