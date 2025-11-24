namespace VolcanionHRM.Domain.Enums;

public enum ContractType
{
    Probation,      // Thử việc
    Definite,       // Có thời hạn
    Indefinite,     // Không thời hạn
    Seasonal,       // Theo mùa
    PartTime,       // Bán thời gian
    Freelance       // Tự do
}

public enum ContractStatus
{
    Draft,
    Active,
    Expired,
    Terminated,
    Renewed
}

public enum HistoryType
{
    Hired,          // Tuyển dụng
    Transfer,       // Chuyển phòng ban
    Promotion,      // Thăng chức
    Demotion,       // Giáng chức
    SalaryChange,   // Thay đổi lương
    PositionChange, // Thay đổi chức vụ
    Resigned,       // Nghỉ việc
    Terminated      // Chấm dứt hợp đồng
}

public enum DocumentType
{
    ID,                 // CMND/CCCD
    Passport,          // Hộ chiếu
    DrivingLicense,    // Bằng lái
    Certificate,       // Chứng chỉ
    Diploma,           // Bằng cấp
    Contract,          // Hợp đồng
    Decision,          // Quyết định
    HealthInsurance,   // Bảo hiểm y tế
    SocialInsurance,   // Bảo hiểm xã hội
    TaxCode,           // Mã số thuế
    BankAccount,       // Tài khoản ngân hàng
    Other              // Khác
}

public enum OvertimeType
{
    Weekday,    // Ngày thường
    Weekend,    // Cuối tuần
    Holiday,    // Ngày lễ
    Night       // Ca đêm
}

public enum OvertimeStatus
{
    Pending,
    Approved,
    Rejected,
    Paid
}

public enum ShiftType
{
    Morning,    // Ca sáng
    Afternoon,  // Ca chiều
    Evening,    // Ca tối
    Night,      // Ca đêm
    Flexible    // Linh hoạt
}

public enum AssignmentType
{
    Regular,    // Thường xuyên
    Temporary,  // Tạm thời
    Recurring,  // Lặp lại
    Replacement // Thay thế
}

public enum AssignmentStatus
{
    Scheduled,  // Đã lên lịch
    Completed,  // Hoàn thành
    Absent,     // Vắng mặt
    Cancelled   // Hủy bỏ
}

public enum RecurrencePattern
{
    Daily,
    Weekly,
    Monthly,
    Custom
}

public enum ComponentType
{
    Earning,    // Thu nhập
    Deduction   // Khấu trừ
}

public enum CalculationType
{
    Fixed,      // Cố định
    Percentage, // Phần trăm
    Custom      // Tùy chỉnh
}

public enum CandidateSource
{
    JobBoard,       // Website tuyển dụng
    Referral,       // Giới thiệu
    LinkedIn,
    Facebook,
    HeadHunter,     // Nhà tuyển dụng
    WalkIn,         // Đến trực tiếp
    Internal,       // Nội bộ
    Other
}

public enum CandidateStatus
{
    New,
    Screening,
    Interview,
    TechnicalTest,
    FinalInterview,
    Offer,
    Hired,
    Rejected,
    Withdrawn       // Rút lui
}

public enum InterviewType
{
    Phone,
    Video,
    InPerson,
    Technical,
    HR,
    Final
}

public enum InterviewStatus
{
    Scheduled,
    Rescheduled,
    Completed,
    Cancelled,
    NoShow          // Không đến
}

public enum InterviewResult
{
    Pass,
    Fail,
    OnHold          // Tạm giữ
}

public enum ReviewPeriod
{
    Monthly,
    Quarterly,
    Biannual,       // 6 tháng
    Annual
}

public enum ReviewStatus
{
    Draft,
    Submitted,
    Approved,
    Rejected,
    Acknowledged    // Đã xác nhận bởi nhân viên
}

public enum KPICategory
{
    Productivity,   // Năng suất
    Quality,        // Chất lượng
    Efficiency,     // Hiệu quả
    Revenue,        // Doanh thu
    CustomerService,// Dịch vụ khách hàng
    Innovation,     // Đổi mới
    Teamwork,       // Làm việc nhóm
    Custom          // Tùy chỉnh
}

public enum MeasurementUnit
{
    Number,         // Số lượng
    Percentage,     // Phần trăm
    Currency,       // Tiền tệ
    Hours,          // Giờ
    Points,         // Điểm
    Custom          // Tùy chỉnh
}

public enum KPIStatus
{
    Active,
    InProgress,
    Achieved,
    NotAchieved,
    Cancelled
}

public enum AuditType
{
    Create,
    Update,
    Delete,
    Login,
    Logout,
    Export,
    Import,
    Approve,
    Reject,
    Other
}
