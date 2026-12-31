using Shared.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Repository.Utils
{
    public static class ApiResponseHelper
    {
        public static ApiResponse<T>
            Create<T>(IEnumerable<T> rows, string? Message = null, string? Token = null) where T : ApiMetadata
        {
            var list = rows.ToList();
            var first = rows.FirstOrDefault();

            return new ApiResponse<T>
            {
                Success = true,
                Message = Message,
                Token = Token,
                Data = list,
                Metadata = first == null ? null : new ApiMetadata
                {
                    Search = first.Search,
                    TotalCount = first.TotalCount,
                    PageNumber = first.PageNumber,
                    PageSize = first.PageSize,
                }
            };
        }
    }
}
