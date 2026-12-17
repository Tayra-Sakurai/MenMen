// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Purirun.DataAnnotations
{
    public class TimePastAttribute : ValidationAttribute
    {
        public TimePastAttribute(string dateProperty)
        {
            DateProperty = dateProperty;
        }

        public string DateProperty { get; }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            TimeSpan? ts = value as TimeSpan?;

            if (ts is not TimeSpan time)
                return new("You must select a valid time.");

            object instance = validationContext.ObjectInstance;
            DateTimeOffset? dateTimeOffset1 = instance.GetType().GetProperty(DateProperty)?.GetValue(instance) as DateTimeOffset?;

            if (dateTimeOffset1 is not DateTimeOffset dateTimeOffset)
                return new("You must select a valid date.");

            DateTime dateTime = dateTimeOffset.LocalDateTime.Date.Add(time);

            if (dateTime < DateTime.Now)
                return ValidationResult.Success;

            return new("The date and time must be in the past.");
        }
    }
}
