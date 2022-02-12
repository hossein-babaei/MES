using MES.Application.Library.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace MES.Application.SearchModels.Scheduler
{
    public class SchedulerPlanSearchModel
    {
        public long Id { get; set; }
        public string Title { get; set; }

        [EnumDataType(typeof(SchedulerPlanTypes))]
        public SchedulerPlanTypes Type { get; set; }

        [EnumDataType(typeof(SchedulerPlanFrequency))]
        public SchedulerPlanFrequency Frequency { get; set; }
        public int RecursEvery { get; set; }
        public DateTime? OneTimeOccurrenceTime { get; set; }
        public string Weekdays { get; set; }
        public int DayOfMonth { get; set; } // day {DayOfMonth} of every {RecursEvery} month(s)

        [EnumDataType(typeof(SchedulerPlanDailyFrequence))]
        public SchedulerPlanDailyFrequence DailyFrequenceType { get; set; }
        public int DailyOnceTime { get; set; } //h * 60 + m
        public int DailyEveryTime { get; set; }

        [EnumDataType(typeof(SchedulerPlanDailyEveryTimeTypes))]
        public SchedulerPlanDailyEveryTimeTypes DailyEveryType { get; set; }
        public int DailyEveryStartingAtTime { get; set; } //h * 60 + m
        public int DailyEveryEndingAtTime { get; set; } //h * 60 + m
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool IsActive { get; set; } = true;
        public ICollection<SchedulerActionPlanSearchModel> SchedulerActionPlans_SchedulerPlanId { get; set; }
    }
}
