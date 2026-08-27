using NadjiPosao.Application;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.Application.Logging;
using NadjiPosao.Domain;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace NadjiPosao.Implementation
{
    public class UseCaseHandler
    {
        private IApplicationUser _user;
        private IUseCaseLogger _logger;

        public UseCaseHandler(IApplicationUser user, IUseCaseLogger logger)
        {
            _user = user;
            _logger = logger;
        }

        private void HandleAuthorization(IUseCase useCase)
        {
            if (!_user.AllowedUseCases.Contains(useCase.Id))
            {
                throw new UnauthorizedUseCaseException(_user.Username, useCase.Name);
                
            }
        }

        public void ExecuteCommand<TRequest>(ICommand<TRequest> command, TRequest request)
        {
            HandleAuthorization(command);

            Stopwatch stopwatch = Stopwatch.StartNew();

            stopwatch.Start();

            command.Execute(request);

            stopwatch.Stop();

            _logger.Log(_user.Username, _user.Id, request, command.Name);

            Console.WriteLine($"{_user.Username} has executed use case: {command.Name} " + stopwatch.ElapsedMilliseconds + " ms.");
        }

        public TResult ExecuteQuery<TParam, TResult>(IQuery<TParam, TResult> query, TParam request)
            where TResult : class
        {
            HandleAuthorization(query);
            Stopwatch stopwatch = Stopwatch.StartNew();

            stopwatch.Start();

            var result = query.Execute(request);

            stopwatch.Stop();

            _logger.Log(_user.Username, _user.Id, request, query.Name);

            Console.WriteLine($"{_user.Username} has executed use case: {query.Name} " + stopwatch.ElapsedMilliseconds + " ms.");

            return result;
        }
    }
}