using Cuentas.Application.DTOs;
using FluentValidation;

namespace Cuentas.Application.Validators;

public sealed class CrearCuentaValidator : AbstractValidator<CrearCuentaRequest>
{
    public CrearCuentaValidator()
    {
        RuleFor(request => request.NumeroCuenta).NotEmpty().MaximumLength(30);
        RuleFor(request => request.TipoCuenta).NotEmpty().MaximumLength(30);
        RuleFor(request => request.SaldoInicial).GreaterThanOrEqualTo(0);
        RuleFor(request => request.ClienteId).GreaterThan(0);
    }
}

public sealed class ActualizarCuentaValidator : AbstractValidator<ActualizarCuentaRequest>
{
    public ActualizarCuentaValidator()
    {
        RuleFor(request => request.NumeroCuenta).NotEmpty().MaximumLength(30);
        RuleFor(request => request.TipoCuenta).NotEmpty().MaximumLength(30);
        RuleFor(request => request.ClienteId).GreaterThan(0);
    }
}

public sealed class ActualizarParcialCuentaValidator : AbstractValidator<ActualizarParcialCuentaRequest>
{
    public ActualizarParcialCuentaValidator()
    {
        RuleFor(request => request).Must(request =>
                request.NumeroCuenta is not null ||
                request.TipoCuenta is not null ||
                request.ClienteId.HasValue ||
                request.Estado.HasValue)
            .WithMessage("Debe especificar al menos un campo para actualizar.");
        When(request => request.NumeroCuenta is not null, () =>
            RuleFor(request => request.NumeroCuenta).NotEmpty().MaximumLength(30));
        When(request => request.TipoCuenta is not null, () =>
            RuleFor(request => request.TipoCuenta).NotEmpty().MaximumLength(30));
        When(request => request.ClienteId.HasValue, () =>
            RuleFor(request => request.ClienteId).GreaterThan(0));
    }
}

public sealed class CrearMovimientoValidator : AbstractValidator<CrearMovimientoRequest>
{
    public CrearMovimientoValidator()
    {
        RuleFor(request => request.CuentaId).GreaterThan(0);
        RuleFor(request => request.TipoMovimiento).NotEmpty().MaximumLength(30);
        RuleFor(request => request.Valor).NotEqual(0);
        RuleFor(request => request.Fecha).NotEqual(default(DateTimeOffset));
    }
}

public sealed class ActualizarMovimientoValidator : AbstractValidator<ActualizarMovimientoRequest>
{
    public ActualizarMovimientoValidator()
    {
        RuleFor(request => request.TipoMovimiento).NotEmpty().MaximumLength(30);
        RuleFor(request => request.Valor).NotEqual(0);
        RuleFor(request => request.Fecha).NotEqual(default(DateTimeOffset));
    }
}

public sealed class ActualizarParcialMovimientoValidator : AbstractValidator<ActualizarParcialMovimientoRequest>
{
    public ActualizarParcialMovimientoValidator()
    {
        RuleFor(request => request).Must(request =>
                request.TipoMovimiento is not null ||
                request.Valor.HasValue ||
                request.Fecha.HasValue)
            .WithMessage("Debe especificar al menos un campo para actualizar.");
        When(request => request.TipoMovimiento is not null, () =>
            RuleFor(request => request.TipoMovimiento).NotEmpty().MaximumLength(30));
        When(request => request.Valor.HasValue, () =>
            RuleFor(request => request.Valor).NotEqual(0));
        When(request => request.Fecha.HasValue, () =>
            RuleFor(request => request.Fecha).NotEqual(default(DateTimeOffset)));
    }
}
