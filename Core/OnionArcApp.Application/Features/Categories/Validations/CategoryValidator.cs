using FluentValidation;
using OnionArcApp.Application.Features.Categories.Commands;
using OnionArcApp.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnionArcApp.Application.Features.Categories.Validations
{
    public class CategoryValidator : AbstractValidator<Category>
    {
        public CategoryValidator()
        {
            RuleFor(c => c.Name)
                .NotEmpty().WithMessage("Kategori adı boş bırakılamaz.")
                .MaximumLength(100).WithMessage("Kategori adı 100 karakteri geçemez.");
        }
    }
}
