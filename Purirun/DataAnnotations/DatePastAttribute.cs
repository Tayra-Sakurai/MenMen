// SPDX-FileCopyrighText: 2026 Tayra Sakurai
// SPDX-License-Identifier: GPL-3.0-or-later

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Purirun.DataAnnotations
{
    public class DatePastAttribute : ValidationAttribute
    {
        public DatePastAttribute(string timeProperty)
        {
            TimeProperty = timeProperty;
        }

        public string TimeProperty { get; }

        protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
        {
            object instance = validationContext.ObjectInstance;
            TimeSpan? time = instance.GetType().GetProperty(TimeProperty)?.GetValue(instance) as TimeSpan?;

            if (time is not TimeSpan timeValue)
                return new("You must select a valid time.");

            DateTimeOffset? dateTimeOffset = value as DateTimeOffset?;

            if (dateTimeOffset is not DateTimeOffset date)
                return new("The date must not be an empty value.");

            DateTime dateTime = date.LocalDateTime.Date.Add(timeValue);

            if (dateTime < DateTime.Now)
                return ValidationResult.Success;

            return new("The date and time must be one in the past.");
        }
    }
}
