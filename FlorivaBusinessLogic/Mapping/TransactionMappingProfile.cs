using AutoMapper;
using FlorivaBusinessLogic.DTO.Cart;
using FlorivaBusinessLogic.DTO.Invoice;
using FlorivaBusinessLogic.DTO.Notification;
using FlorivaBusinessLogic.DTO.Order;
using FlorivaBusinessLogic.DTO.Payment;
using FlorivaDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Mapping
{
    public class TransactionMappingProfile : Profile
    {
        public TransactionMappingProfile()
        {
            CreateMap<CartItemCreateDTO, CartItem>();
            CreateMap<CartItemCreateDTO, CartItem>();

            CreateMap<CartItem, CartItemResponseDTO>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.ProductName))
                .ForMember(dest => dest.UnitPrice,
                    opt => opt.MapFrom(src => src.Product.Price))
                .ForMember(dest => dest.ImagePath,
                    opt => opt.MapFrom(src =>
                        src.Product.ProductImages
                            .Select(img => img.ImagePath)
                            .FirstOrDefault()))
                .ForMember(dest => dest.Subtotal,
                    opt => opt.MapFrom(src =>
                        src.Product.Price * src.Quantity));
            CreateMap<Cart, CartResponseDTO>()
                .ForMember(dest => dest.TotalAmount,
                    opt => opt.MapFrom(src =>
                        src.CartItems.Sum(x => x.Product.Price * x.Quantity)));


            CreateMap<OrderCreateDTO, Order>();
            CreateMap<OrderItem, OrderItemResponseDTO>()
                .ForMember(dest => dest.ProductName,
                    opt => opt.MapFrom(src => src.Product.ProductName));

            CreateMap<Order, OrderResponseDTO>();


            CreateMap<PaymentCreateDTO, Payment>();
            CreateMap<Payment, PaymentResponseDTO>();

            CreateMap<Invoice, InvoiceResponseDTO>();

            CreateMap<Notification, NotificationResponseDTO>();
        }
    }
}
