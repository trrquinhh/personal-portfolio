#nullable enable annotations
using Microsoft.AspNetCore.Identity;

namespace _87252020341_DuongNgocTrucQuynh.Extension;

public class VietnameseIdentityErrorDescriber : IdentityErrorDescriber
{
    private static IdentityError CreateError(string code, string description)
    {
        return new IdentityError
        {
            Code = code,
            Description = description
        };
    }

    public override IdentityError DefaultError()
        => CreateError(nameof(DefaultError),
            "Đã xảy ra lỗi. Vui lòng thử lại.");

    public override IdentityError ConcurrencyFailure()
        => CreateError(nameof(ConcurrencyFailure),
            "Dữ liệu đã thay đổi. Vui lòng tải lại trang và thử lại.");

    public override IdentityError PasswordMismatch()
        => CreateError(nameof(PasswordMismatch),
            "Mật khẩu không chính xác.");

    public override IdentityError InvalidToken()
        => CreateError(nameof(InvalidToken),
            "Mã xác thực không hợp lệ hoặc đã hết hạn.");

    public override IdentityError RecoveryCodeRedemptionFailed()
        => CreateError(nameof(RecoveryCodeRedemptionFailed),
            "Mã khôi phục không hợp lệ.");

    public override IdentityError LoginAlreadyAssociated()
        => CreateError(nameof(LoginAlreadyAssociated),
            "Phương thức đăng nhập này đã được liên kết với tài khoản khác.");

    public override IdentityError InvalidUserName(string? userName)
        => CreateError(nameof(InvalidUserName),
            "Tên đăng nhập không hợp lệ.");

    public override IdentityError InvalidEmail(string? email)
        => CreateError(nameof(InvalidEmail),
            "Địa chỉ email không hợp lệ.");

    public override IdentityError DuplicateUserName(string userName)
        => CreateError(nameof(DuplicateUserName),
            "Tên đăng nhập đã được sử dụng.");

    public override IdentityError DuplicateEmail(string email)
        => CreateError(nameof(DuplicateEmail),
            "Địa chỉ email đã được sử dụng.");

    public override IdentityError InvalidRoleName(string? role)
        => CreateError(nameof(InvalidRoleName),
            "Tên vai trò không hợp lệ.");

    public override IdentityError DuplicateRoleName(string role)
        => CreateError(nameof(DuplicateRoleName),
            "Tên vai trò đã tồn tại.");

    public override IdentityError UserAlreadyHasPassword()
        => CreateError(nameof(UserAlreadyHasPassword),
            "Tài khoản đã có mật khẩu.");

    public override IdentityError UserLockoutNotEnabled()
        => CreateError(nameof(UserLockoutNotEnabled),
            "Tài khoản chưa được bật chức năng khóa.");

    public override IdentityError UserAlreadyInRole(string role)
        => CreateError(nameof(UserAlreadyInRole),
            "Tài khoản đã thuộc vai trò này.");

    public override IdentityError UserNotInRole(string role)
        => CreateError(nameof(UserNotInRole),
            "Tài khoản không thuộc vai trò này.");

    public override IdentityError PasswordTooShort(int length)
        => CreateError(nameof(PasswordTooShort),
            $"Mật khẩu phải có ít nhất {length} ký tự.");

    public override IdentityError PasswordRequiresUniqueChars(int uniqueChars)
        => CreateError(nameof(PasswordRequiresUniqueChars),
            $"Mật khẩu phải có ít nhất {uniqueChars} ký tự khác nhau.");

    public override IdentityError PasswordRequiresNonAlphanumeric()
        => CreateError(nameof(PasswordRequiresNonAlphanumeric),
            "Mật khẩu phải chứa ít nhất một ký tự đặc biệt.");

    public override IdentityError PasswordRequiresDigit()
        => CreateError(nameof(PasswordRequiresDigit),
            "Mật khẩu phải chứa ít nhất một chữ số (0-9).");

    public override IdentityError PasswordRequiresLower()
        => CreateError(nameof(PasswordRequiresLower),
            "Mật khẩu phải chứa ít nhất một chữ cái viết thường (a-z).");

    public override IdentityError PasswordRequiresUpper()
        => CreateError(nameof(PasswordRequiresUpper),
            "Mật khẩu phải chứa ít nhất một chữ cái viết hoa (A-Z).");
}