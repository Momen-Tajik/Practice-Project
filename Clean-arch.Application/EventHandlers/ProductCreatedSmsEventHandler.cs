using Clean_arch.Contracts;
using Clean_arch.Domain.ProductAggregate.Events;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Clean_arch.Application.EventHandlers
{
    public class ProductCreatedSmsEventHandler : INotificationHandler<ProductCreated>
    {
        private readonly ISmsService _smsService;

        public ProductCreatedSmsEventHandler(ISmsService smsService)
        {
            _smsService = smsService;
        }

        public  Task Handle(ProductCreated notification, CancellationToken cancellationToken)
        {
            _smsService.SendSms(new SmsBody());
            return  Task.CompletedTask;
        }
    }
}
