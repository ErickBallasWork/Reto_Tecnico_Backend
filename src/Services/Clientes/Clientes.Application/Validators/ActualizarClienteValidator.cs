using Clientes.Application.DTOs;
using FluentValidation;

namespace Clientes.Application.Validators;

public sealed class ActualizarClienteValidator : AbstractValidator<ActualizarClienteRequest>
{
    public ActualizarClienteValidator()
    {
        RuleFor(request => request.Nombre).NotEmpty().MaximumLength(120);
        RuleFor(request => request.Genero).MaximumLength(30);
        RuleFor(request => request.Edad).InclusiveBetween(0, short.MaxValue).When(request => request.Edad.HasValue);
        RuleFor(request => request.Identificacion).NotEmpty().MaximumLength(30);
        RuleFor(request => request.Direccion).NotEmpty().MaximumLength(200);
        RuleFor(request => request.Telefono).NotEmpty().MaximumLength(30);
        RuleFor(request => request.Contrasena).NotEmpty().MaximumLength(255);
    }
}
