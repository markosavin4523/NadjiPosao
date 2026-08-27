using NadjiPosao.Application.DTO.Response;
using NadjiPosao.Application.DTO.Search;
using System;
using System.Collections.Generic;
using System.Text;

namespace NadjiPosao.Application.Queries
{
    public interface IGetCitiesQuery : IQuery<CitySearch, IEnumerable<CityDto>>
    {
    }
}
