/* code goes here */
/* Thiết lập các trình xử lý sự kiện */
function init() {
    document.getElementById("sampleForm").addEventListener("submit",
        checkForEmptyFields);
}
/* Khởi tạo các trình xử lý sự kiện khi trang được tải */
window.addEventListener("load", init);
/* Đảm bảo các trường form không để trống */
function checkForEmptyFields(e) {
    // ẩn vùng hiển thị thông báo lỗi
    var errorArea = document.getElementById("errors");
    errorArea.className = "hidden";
    var cssSelector = "input[type=text],input[type=password]";
    var fields = document.querySelectorAll(cssSelector);
    // duyệt qua tất cả các trường và kiểm tra xem có trường nào trống hay không
    var fieldList = [];
    for (i = 0; i < fields.length; i++) {
        if (fields[i].value == null || fields[i].value == "") {
            // ngăn gửi biểu mẫu nếu có trường trống
            e.preventDefault();
            fieldList.push(fields[i]);
        }
    }
    // tạo thông báo lỗi nếu có trường trống
    var msg = "The following fields can't be empty: ";
    if (fieldList.length > 0) {
        for (i = 0; i < fieldList.length; i++) {
            msg += fieldList[i].id + ",";
        }
        errorArea.innerHTML = "<p>" + msg + "</p>";
        errorArea.className = "visible";
    }
}
