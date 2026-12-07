/* put your event code here */
// //b2 -- tạo sự kiện click cho các phần tử có class là panel
// $(".panel").click(function() {
//     $("#message").html("You clicked in the panel");
// });
//b3,b4,b5 -- tạo sự kiện click cho các phần tử có class là panel
$(function () {
    // chaining handlers
    $(".panel")
        .on("mousemove",function (e) {
            $("#message").html("x=" + e.pageX 
                + " y=" + e.pageY);
        })
        .on("mouseleave",function (e) {
            $("#message").html("goodbye!");
        })
        .on("click",function () {
            $("#message").html("stopped move reporting");
            $(".panel").off("mousemove");
        });
});
