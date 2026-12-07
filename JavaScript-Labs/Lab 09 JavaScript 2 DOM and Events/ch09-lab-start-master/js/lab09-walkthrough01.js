
//b2
var msg = document.getElementById("msgArea");
msg.value = "here is some text";
//b3
// var title = document.getElementById("pageTitle");
// title.innerHTML = "New Title";
//b4
document.getElementById("pageTitle").innerHTML = "Even newer title";
//b5 -- .innerHTML lấy ra nội dung HTML bên trong thẻ
//msg.value = document.getElementById("first").innerHTML;
//b6 -- .innerText lấy ra nội dung text bên trong thẻ
msg.value = document.getElementById("first").innerText;
//b7
msg.value = "My class is " + msg.getAttribute("class");
//b8
var elem = document.getElementsByTagName("textarea");
elem[0].value = "selected by tag name";
//b9 lấy nd text của tất cả các thẻ span
elem = document.getElementsByTagName("span");
for (i = 0; i < elem.length; i++) {
    document.getElementById("msgArea").value += "\n" + elem[i].innerText;
}
//b10 lấy nd text của tất cả các thẻ có class là count-number
document.getElementById("msgArea").value = ""; //xóa hết nội dung cũ
var counts = document.getElementsByClassName("count-number");
for (i = 0; i < counts.length; i++) {
    document.getElementById("msgArea").value += "\n" + counts[i].innerText;
}
//b11 -- .querySelector // lấy ra thẻ đầu tiên phù hợp với selector
var ps = document.querySelector("#first p"); //lấy thẻ p đầu tiên bên trong thẻ có id là first
document.getElementById("msgArea").value = ps.innerHTML; //lấy nội dung HTML bên trong thẻ p
//b12 
ps = document.querySelectorAll("#first p"); //lấy tất cả các thẻ p bên trong thẻ có id là first 
for (i = 0; i < ps.length; i++) {
    document.getElementById("msgArea").value += ps[i].innerHTML + "\n";
}
//b13 // ẩn thẻ có id là msgArea
document.getElementById("msgArea").setAttribute("class", "hidden");
//b14 // thay đổi màu nền của thẻ có id là features
document.getElementById("features").style.backgroundColor = "green";