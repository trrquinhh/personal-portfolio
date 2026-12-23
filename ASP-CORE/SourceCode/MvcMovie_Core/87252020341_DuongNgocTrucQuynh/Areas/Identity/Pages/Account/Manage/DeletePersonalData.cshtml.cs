// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;

namespace _87252020341_DuongNgocTrucQuynh.Areas.Identity.Pages.Account.Manage
{
    public class DeletePersonalDataModel : PageModel
    {
        private readonly UserManager<IdentityUser> _userManager;
        private readonly SignInManager<IdentityUser> _signInManager;
        private readonly ILogger<DeletePersonalDataModel> _logger;

        public DeletePersonalDataModel(
            UserManager<IdentityUser> userManager,
            SignInManager<IdentityUser> signInManager,
            ILogger<DeletePersonalDataModel> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; }

        public class InputModel
        {
            [Required(ErrorMessage = "Vui lòng nhập mật khẩu.")]
            [DataType(DataType.Password)]
            [Display(Name = "Mật khẩu")]
            public string Password { get; set; }
        }

        public bool RequirePassword { get; set; }

        public async Task<IActionResult> OnGet()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound("Không tìm thấy tài khoản.");
            }

            RequirePassword =
                await _userManager.HasPasswordAsync(user);

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _userManager.GetUserAsync(User);

            if (user == null)
            {
                return NotFound("Không tìm thấy tài khoản.");
            }

            RequirePassword =
                await _userManager.HasPasswordAsync(user);

            if (RequirePassword)
            {
                if (!ModelState.IsValid)
                {
                    return Page();
                }

                if (string.IsNullOrEmpty(Input?.Password))
                {
                    ModelState.AddModelError(
                        "Input.Password",
                        "Vui lòng nhập mật khẩu.");

                    return Page();
                }

                if (!await _userManager.CheckPasswordAsync(
                    user, Input.Password))
                {
                    ModelState.AddModelError(
                        "Input.Password",
                        "Mật khẩu không chính xác.");

                    return Page();
                }
            }

            var userId = await _userManager.GetUserIdAsync(user);

            var result = await _userManager.DeleteAsync(user);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Không thể xóa tài khoản. Vui lòng thử lại sau.");

                return Page();
            }

            await _signInManager.SignOutAsync();

            _logger.LogInformation(
                "User with ID '{UserId}' deleted themselves.",
                userId);

            return Redirect("~/");
        }
    }
}