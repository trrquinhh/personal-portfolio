/* code goes here */
//b2 -- add event listener to button
// function simpleHandler(event) {
//     alert("button was clicked");}
//b5 -- ẩn hiện nội dung khi click vào button
// function simpleHandler(event) {
//     var content = document.getElementById("content");
//     if (btn.innerHTML == "Hide") {
//         content.style.display = "none";
//         btn.innerHTML = "Show";
//     }
//     else {
//         content.style.display = "block";
//         btn.innerHTML = "Hide";
//     }
// }
//b6 -- ẩn hiện nội dung khi click vào button với hiệu ứng
function simpleHandler(event) {
    var content = document.getElementById("content");
    if (btn.innerHTML == "Hide") {
        btn.innerHTML = "Show";
        content.className = "makeItDisappear";
        // change the display mode after a 1000 millisecond delay
        setTimeout(function(){
            content.style.display = "none";
        },1000);
    }
    else {
        btn.innerHTML = "Hide";
        content.style.display = "block";
        // change the class after a 500 millisecond delay
        setTimeout(function(){
            content.className = "makeItNormal";
        },500);
    }
}
var btn = document.getElementById("testButton");
btn.addEventListener("click", simpleHandler);
//b3 -- thay đổi màu ảnh khi rê chuột vào ảnh
var img = document.getElementById("mainImage");
/* changes the style of the image when it is moused over */
img.addEventListener("mouseover", function (event) {
    img.className = "makeItGray";
});
//b4 -- khôi phục màu ảnh khi rê chuột ra khỏi ảnh
/* remove the styling when mouse leaves image */
img.addEventListener("mouseout", function (event) {
    img.className = "makeItNormal";
});