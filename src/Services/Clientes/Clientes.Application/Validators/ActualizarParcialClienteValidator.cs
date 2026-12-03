using Clientes.Application.DTOs;
using FluentValidation;

namespace Clientes.Application.Validators;

public sealed class ActualizarParcialClienteValidator : AbstractValidator<ActualizarParcialClienteRequest>
{
    public ActualizarParcialClienteValidator()
    {
        RuleFor(request => request)
            .Must(request =>
                request.Nombre is not null ||
                request.Genero is not null ||
                request.Edad.HasValue ||
                request.Identificacion is not null ||
                request.Direccion is not null ||
                request.Telefono is not null ||
                request.Contrasena is not null ||
                request.Estado.HasValue)
            .WithMessage("Debe proporcionar al menos un campo para actualizar.");

        RuleFor(request => request.Nombre).NotEmpty().MaximumLength(120).When(request => request.Nombre is not null);
        RuleFor(request => request.Genero).NotEmpty().MaximumLength(30).When(request => request.Genero is not null);
        RuleFor(request => request.Edad).InclusiveBetween(0, short.MaxValue).When(request => request.Edad.HasValue);
        RuleFor(request => request.Identificacion).NotEmpty().MaximumLength(30).When(request => request.Identificacion is not null);
        RuleFor(request => request.Direccion).NotEmpty().MaximumLength(200).When(request => request.Direccion is not null);
        RuleFor(request => request.Telefono).NotEmpty().MaximumLength(30).When(request => request.Telefono is not null);
        RuleFor(request => request.Contrasena).NotEmpty().MaximumLength(255).When(request => request.Contrasena is not null);
    }
}
