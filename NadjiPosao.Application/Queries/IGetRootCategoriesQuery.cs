using NadjiPosao.Application.DTO.Response;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Queries
{
    public interface IGetRootCategoriesQuery : IQuery<object, IEnumerable<CategoryDto>>
    {

    }
}
