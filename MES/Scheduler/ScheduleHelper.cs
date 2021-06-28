using MES.Data.Scheduler;
using MES.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Scheduler
{
    public class ScheduleHelper
    {
        public static TimeSpan CalculateInterval(SchedulerPlan plan,ref DateTime? lastRunDate)
        {
            DateTime lastRun = lastRunDate ?? plan.StartDate;
            DateTime executableDate = lastRun;

            if (plan.Type == (byte)SchedulerPlanTypes.OneTime)
                executableDate = (DateTime)plan.OneTimeOccurrenceTime;
            else
            {
                if (plan.DailyFrequenceType == (byte)SchedulerPlanDailyFrequence.OccursOnce)
                {
                    if (plan.Frequency == (byte)SchedulerPlanFrequency.Weekly)
                        CalclateFirstExecuteDate(plan, ref executableDate);

                    CalculateOccuresOnce(plan, lastRunDate, ref executableDate);
                }
                else if (plan.DailyFrequenceType == (byte)SchedulerPlanDailyFrequence.OccursEvery)
                {
                    if (plan.Frequency == (byte)SchedulerPlanFrequency.Daily)
                    {

                        int days = DateTime.Now.Date.Subtract(executableDate.Date).Days / plan.RecursEvery;
                        days *= plan.RecursEvery;

                        executableDate = executableDate.AddDays(days);
                        executableDate = new DateTime(executableDate.Year, executableDate.Month, executableDate.Day, plan.DailyEveryStartingAtTime / 60, plan.DailyEveryStartingAtTime % 60, 0);


                        while (executableDate < DateTime.Now)
                            CalculateOccuresEvery(plan, ref executableDate, null, plan.RecursEvery, 0);

                    }
                    else if (plan.Frequency == (byte)SchedulerPlanFrequency.Weekly)
                    {
                        List<string> weekDays = new();
                        if (plan.Frequency == (byte)SchedulerPlanFrequency.Weekly && plan.Weekdays != null)
                            weekDays = plan.Weekdays.Split(",").OrderBy(o => Convert.ToByte(o)).ToList();

                        var cal = new GregorianCalendar();
                        DayOfWeek firstDay = DayOfWeek.Saturday;
                        CalendarWeekRule rule;

                        rule = CalendarWeekRule.FirstDay;
                        var weekNumber = cal.GetWeekOfYear(executableDate, rule, firstDay);

                        int RecursEveryDays = 0;
                        if (weekDays.Any())
                        {
                            if (!weekDays.Contains(((byte)executableDate.DayOfWeek).ToString()))
                                calcNextDate(executableDate);
                            var _executableDate = executableDate;

                            void calcNextDate(DateTime exeDate)
                            {
                                int startDate = (int)exeDate.DayOfWeek;
                                var n = weekDays.IndexOf(startDate.ToString()) + 1;
                                if (n > weekDays.Count - 1)
                                    n = 0;

                                int targetDate = Convert.ToInt16(weekDays[n]);
                                if (targetDate <= startDate)
                                    targetDate += 7;

                                var nextWeekNumber = cal.GetWeekOfYear(exeDate.AddDays(targetDate - startDate), rule, firstDay);
                                if (nextWeekNumber != weekNumber)
                                    executableDate = exeDate.AddDays((targetDate - startDate) + (plan.RecursEvery - 1) * 7);
                                else
                                    executableDate = exeDate.AddDays(targetDate - startDate);
                            }

                            calcNextDate(executableDate);

                            if (executableDate < DateTime.Now)
                            {
                                _executableDate = executableDate;
                                calcNextDate(executableDate);
                            }

                            if (executableDate > DateTime.Now && _executableDate > DateTime.Now)
                            {
                                executableDate = _executableDate;
                                _executableDate = lastRun;
                            }

                            RecursEveryDays = (int)executableDate.Subtract(_executableDate).TotalDays;
                        }
                        else
                            RecursEveryDays = plan.Frequency == (byte)SchedulerPlanFrequency.Daily ? plan.RecursEvery : plan.Frequency == (byte)SchedulerPlanFrequency.Weekly ? plan.RecursEvery * 7 : 0;


                        int days = DateTime.Now.Date.Subtract(executableDate.Date).Days / RecursEveryDays;
                        days *= RecursEveryDays;

                        executableDate = executableDate.AddDays(days);
                        executableDate = new DateTime(executableDate.Year, executableDate.Month, executableDate.Day, plan.DailyEveryStartingAtTime / 60, plan.DailyEveryStartingAtTime % 60, 0);

                        while (executableDate < DateTime.Now)
                            CalculateOccuresEvery(plan, ref executableDate, weekDays, RecursEveryDays, 0);

                    }
                    else if (plan.Frequency == (byte)SchedulerPlanFrequency.Monthly)
                    {
                        int RecursEveryMonths = plan.RecursEvery;

                        int months = (((DateTime.Now.Year - executableDate.Year) * 12) + DateTime.Now.Month - executableDate.Month) / RecursEveryMonths;
                        months *= RecursEveryMonths;

                        executableDate = executableDate.AddMonths(months);
                        DateTime calcDate(int i)
                        {
                            return new DateTime(executableDate.Year, executableDate.Month, plan.DayOfMonth - i, plan.DailyEveryStartingAtTime / 60, plan.DailyEveryStartingAtTime % 60, 0);
                        }
                        DateTime date = DateTime.MinValue;
                        var i = 0;
                        while (date == DateTime.MinValue)
                        {
                            try
                            {
                                date = calcDate(i);
                            }
                            catch { i++; }
                        }
                        executableDate = date;

                        while (executableDate < DateTime.Now)
                            CalculateOccuresEvery(plan, ref executableDate, null, 0, RecursEveryMonths);

                    }
                }
            }
            Console.WriteLine(executableDate);
            lastRunDate = executableDate;
            return executableDate.Subtract(lastRun);
        }

        private static void CalclateFirstExecuteDate(SchedulerPlan plan, ref DateTime executableDate)
        {
            List<string> weekDays = new();
            if (plan.Frequency == (byte)SchedulerPlanFrequency.Weekly && plan.Weekdays != null)
                weekDays = plan.Weekdays.Split(",").OrderBy(o => Convert.ToByte(o)).ToList();

            if (weekDays.Any())
            {
                var cal = new GregorianCalendar();
                DayOfWeek firstDay = DayOfWeek.Saturday;
                CalendarWeekRule rule;

                rule = CalendarWeekRule.FirstDay;

                var weekNumber = cal.GetWeekOfYear(executableDate, rule, firstDay);
                var execDate = executableDate;

                if (!weekDays.Contains(((byte)executableDate.DayOfWeek).ToString()))
                {

                    void calcNextDate(DateTime exeDate)
                    {
                        int startDate = (int)exeDate.DayOfWeek;
                        var n = weekDays.IndexOf(startDate.ToString()) + 1;
                        if (n > weekDays.Count - 1)
                            n = 0;

                        int targetDate = Convert.ToInt16(weekDays[n]);
                        if (targetDate <= startDate)
                            targetDate += 7;

                        var nextWeekNumber = cal.GetWeekOfYear(exeDate.AddDays(targetDate - startDate), rule, firstDay);

                        if (nextWeekNumber != weekNumber)
                            execDate = exeDate.AddDays((targetDate - startDate) + (plan.RecursEvery - 1) * 7);
                        else
                            execDate = exeDate.AddDays(targetDate - startDate);
                    }

                    calcNextDate(executableDate);
                    executableDate = execDate;

                    if (executableDate < DateTime.Now)
                    {
                        calcNextDate(executableDate);
                    }
                }

                executableDate = new DateTime(executableDate.Year, executableDate.Month, executableDate.Day, plan.DailyOnceTime / 60, plan.DailyOnceTime % 60, 0);
            }
        }

        private static void CalculateOccuresEvery(SchedulerPlan plan, ref DateTime executableDate, List<string> weekDays, int recursEveryDays, int recursEveryMonths)
        {

            if (plan.DailyEveryStartingAtTime != 0 || plan.DailyEveryEndingAtTime != (23 * 60 + 59))
            {
                int totalMinutes = 0;

                if (weekDays != null && weekDays.Any() && !weekDays.Contains(((byte)executableDate.DayOfWeek).ToString()))
                    totalMinutes = (executableDate.Hour * 60) + executableDate.Minute + plan.DailyEveryEndingAtTime;

                else
                    totalMinutes = (executableDate.Hour * 60) + executableDate.Minute;

                if (totalMinutes < plan.DailyEveryStartingAtTime)
                    executableDate = new DateTime(executableDate.Year, executableDate.Month, executableDate.Day, plan.DailyEveryStartingAtTime / 60, plan.DailyEveryStartingAtTime % 60, 0);

                else if (totalMinutes > plan.DailyEveryEndingAtTime)
                {
                    executableDate = executableDate.AddDays(recursEveryDays);
                    executableDate = new DateTime(executableDate.Year, executableDate.Month, executableDate.Day, plan.DailyEveryStartingAtTime / 60, plan.DailyEveryStartingAtTime % 60, 0);
                }
                else
                {
                    var executableDateCache = executableDate;
                    if (plan.DailyEveryType == (byte)SchedulerPlanDailyEveryTimeTypes.Hours)
                        executableDate = executableDate.AddHours(plan.DailyEveryTime);

                    else if (plan.DailyEveryType == (byte)SchedulerPlanDailyEveryTimeTypes.Minutes)
                        executableDate = executableDate.AddMinutes(plan.DailyEveryTime);

                    totalMinutes = (executableDate.Hour * 60) + executableDate.Minute + ((int)executableDate.Date.Subtract(executableDateCache.Date).TotalDays * 3600);

                    if (totalMinutes > plan.DailyEveryEndingAtTime)
                    {
                        if (recursEveryDays != 0)
                            executableDateCache = executableDateCache.AddDays(recursEveryDays);
                        else
                            executableDateCache = executableDateCache.AddMonths(recursEveryMonths);

                        executableDate = new DateTime(executableDateCache.Year, executableDateCache.Month, executableDateCache.Day, plan.DailyEveryStartingAtTime / 60, plan.DailyEveryStartingAtTime % 60, 0);
                    }
                }
            }
            else
            {
                if (plan.DailyEveryType == (byte)SchedulerPlanDailyEveryTimeTypes.Hours)
                    executableDate = executableDate.AddHours(plan.DailyEveryTime);

                else if (plan.DailyEveryType == (byte)SchedulerPlanDailyEveryTimeTypes.Minutes)
                    executableDate = executableDate.AddMinutes(plan.DailyEveryTime);
            }
        }

        private static void CalculateOccuresOnce(SchedulerPlan plan, DateTime? lastrun, ref DateTime executableDate)
        {
            if (executableDate > DateTime.Now)
                return;

            executableDate = new DateTime(executableDate.Year, executableDate.Month, executableDate.Day, plan.DailyOnceTime / 60, plan.DailyOnceTime % 60, 0);
            int RecursEveryMonths = plan.Frequency == (byte)SchedulerPlanFrequency.Monthly ? plan.RecursEvery : 0;
            int RecursEveryDays = plan.Frequency == (byte)SchedulerPlanFrequency.Daily ? plan.RecursEvery : plan.Frequency == (byte)SchedulerPlanFrequency.Weekly ? plan.RecursEvery * 7 : 0;

            if (RecursEveryDays != 0)
            {
                List<string> weekDays = new();
                if (plan.Frequency == (byte)SchedulerPlanFrequency.Weekly && plan.Weekdays != null)
                    weekDays = plan.Weekdays.Split(",").OrderBy(o => Convert.ToByte(o)).ToList();


                if (weekDays.Any())
                {
                    var execDate = executableDate;
                    var _executableDate = execDate;
                    void calcNextDate(DateTime exeDate)
                    {
                        byte startDate = (byte)exeDate.DayOfWeek;
                        var n = weekDays.IndexOf(startDate.ToString()) + 1;
                        if (n > weekDays.Count - 1)
                            n = 0;

                        byte targetDate = Convert.ToByte(weekDays[n]);
                        if (targetDate <= startDate)
                            targetDate += 7;

                        var addDays = (targetDate - startDate) + ((plan.RecursEvery - 1) * 7);
                        execDate = exeDate.AddDays(addDays);
                    }

                    calcNextDate(executableDate);
                    executableDate = execDate;

                    if (executableDate < DateTime.Now)
                    {
                        _executableDate = executableDate;
                        calcNextDate(executableDate);
                    }

                    if (executableDate > DateTime.Now && _executableDate > DateTime.Now)
                    {
                        executableDate = _executableDate;
                        _executableDate = lastrun ?? plan.StartDate;
                    }

                    RecursEveryDays = (int)executableDate.Subtract(_executableDate).TotalDays * plan.RecursEvery;
                    if (RecursEveryDays == 0)
                        RecursEveryDays = 1 * plan.RecursEvery;
                }

                int day = (int)Math.Ceiling((decimal)DateTime.Now.Date.Subtract(executableDate.Date).Days / RecursEveryDays);
                day *= RecursEveryDays;

                executableDate = executableDate.AddDays(day);
            }
            else
            {
                int months = (((DateTime.Now.Year - executableDate.Year) * 12) + DateTime.Now.Month - executableDate.Month) / RecursEveryMonths;
                months *= RecursEveryMonths;

                executableDate = executableDate.AddMonths(months);
            }

            if (executableDate < DateTime.Now)
            {
                executableDate = executableDate.AddMonths(RecursEveryMonths);
                executableDate = executableDate.AddDays(RecursEveryDays);
                executableDate = new DateTime(executableDate.Year, executableDate.Month, executableDate.Day, plan.DailyOnceTime / 60, plan.DailyOnceTime % 60, 0);
            }
        }

    }
}
