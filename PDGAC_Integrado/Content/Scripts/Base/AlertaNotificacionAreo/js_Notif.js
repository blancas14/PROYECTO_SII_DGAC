$(document).ready(function () {

});

function printdiv(printpage) {

    w = window.open();
    w.document.write($('#print_notif').html());
    w.document.write($('#print_salto').html());
    w.document.write($('#print_notif').html());
    w.print();
    w.close();

}

