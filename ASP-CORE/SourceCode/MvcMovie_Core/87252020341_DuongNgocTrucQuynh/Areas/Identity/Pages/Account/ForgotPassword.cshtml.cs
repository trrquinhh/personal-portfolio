// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace _87252020341_DuongNgocTrucQuynh.Areas.Identity.Pages.Account
{
    public class ForgotPasswordModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly IEmailSender _emailSender;

        public ForgotPasswordModel(UserManager<IdentityUser> userManager, IEmailSender emailSender)
        {
            _userManager = userManager;
            _emailSender = emailSender;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        [TempData]
        public string StatusMessage { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập địa chỉ email.")]
            [EmailAddress(ErrorMessage = "Địa chỉ email không hợp lệ.")]
            [Display(Name = "Email")]
            public string Email { get; set; }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (ModelState.IsValid)
            {
                var user = await _userManager.FindByEmailAsync(Input.Email);

                if (user == null || !(await _userManager.IsEmailConfirmedAsync(user)))
                {
                    StatusMessage = "Yêu cầu đặt lại mật khẩu đã được tiếp nhận. Nếu email thuộc tài khoản đã xác nhận, bạn sẽ nhận được hướng dẫn đặt lại mật khẩu qua email.";

                    return RedirectToPage();
                }

                var code = await _userManager.GeneratePasswordResetTokenAsync(user);
                code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));

                var callbackUrl = Url.Page(
                    "/Account/ResetPassword",
                    pageHandler: null,
                    values: new { area = "Identity", code },
                    protocol: Request.Scheme);

                var storedEmail = await _userManager.GetEmailAsync(user);

                if (string.IsNullOrEmpty(storedEmail))
                {
                    throw new InvalidOperationException("Tài khoản phải có địa chỉ email.");
                }

                await _emailSender.SendEmailAsync(
                    storedEmail,
                    "CINEVERSE - Đặt lại mật khẩu",
                    $"Vui lòng <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>nhấn vào đây</a> để đặt lại mật khẩu tài khoản CINEVERSE của bạn.");

                StatusMessage = "Yêu cầu đặt lại mật khẩu đã được tiếp nhận. Nếu email thuộc tài khoản đã xác nhận, bạn sẽ nhận được hướng dẫn đặt lại mật khẩu qua email.";

                return RedirectToPage();
            }

            return Page();
        }
    }
}
