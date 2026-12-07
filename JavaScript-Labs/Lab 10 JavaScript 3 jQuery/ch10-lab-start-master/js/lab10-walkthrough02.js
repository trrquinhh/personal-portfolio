/* try the different selection calls here */
//b2 -- chọn thẻ textarea có id là msgArea và đổi giá trị của nó
var msg = $('#msgArea');
msg.val("here is some new text");
//b3 -- chọn thẻ h1 có id là first và đổi giá trị của nó
//$('#first').html("new Title");
//b4 -- đổi giá trị của textarea
$('#msgArea').val("My class is " + $('#msgArea').attr("class"));
//b5 -- đổi màu nền của tất cả các button thành màu đỏ
var buttons = $('button');
buttons.css('background-color', 'red');
//b6 -- thay đổi màu nền trang
var temp = $('body');
temp.css("background-color", "ivory");
//b7 -- Thêm class selected vào tất cả phần tử có class center-icons.
$('.center-icons').addClass('selected');