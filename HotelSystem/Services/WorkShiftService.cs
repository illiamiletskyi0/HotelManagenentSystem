using System;
using System.Collections.Generic;
using System.Text;
using Data.Models;
using Repositories;
using Services.DTOs;

namespace Services
{
    public class WorkShiftService
    {
        private readonly WorkShiftRepository _workShiftRepository = new WorkShiftRepository();
        public WorkShiftService()
        {
        }
        public void Add(WorkShiftDto workShift)
        {
            _workShiftRepository.Add(new WorkShift()
            {
                ShiftDate = workShift.ShiftDate,
                StartTime = workShift.StartTime,
                EndTime = workShift.EndTime,
                Status = workShift.Status,
                EmployeeId = workShift.EmployeeId,
                Floor = workShift.Floor
            });
        }
        public void Update(WorkShiftDto workShift)
        {
            _workShiftRepository.Update(new WorkShift()
            {
                Id = workShift.Id.Value,
                ShiftDate = workShift.ShiftDate,
                StartTime = workShift.StartTime,
                EndTime = workShift.EndTime,
                Status = workShift.Status,
                EmployeeId = workShift.EmployeeId,
                Floor = workShift.Floor
            });
        }
        public IEnumerable<WorkShiftDto> GetAll()
        {
            var workShifts = _workShiftRepository.GetAll();
            return workShifts.Select(shift => new WorkShiftDto()
            {
                Id = shift.Id,
                ShiftDate = shift.ShiftDate,
                StartTime = shift.StartTime,
                EndTime = shift.EndTime,
                Status = shift.Status,
                EmployeeId = shift.EmployeeId,
                Floor = shift.Floor
            });
        }
        public void Delete(int id)
        {
            _workShiftRepository.Delete(id);
        }
    }
}
