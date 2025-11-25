$(document).ready(function () {

    $("#btnAddNewEmail").click(function () {
        
        var _table = $(this).attr("data-table");
        var _correo = $("#txtEmail").val();

        var l_correo = [];
        $("#"+ _table+ " tr").each(function () {
            var o_correo = $(this).closest('tr').find("span.correo").html();
            l_correo.push(o_correo);
        });


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/TramitePVN/ValidEmail',
            type: 'POST',
            data: JSON.stringify({
                correo: _correo,
                l_correoCC: l_correo
            }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorEmail", "ulListaErrorEmail", data.errores);
                } else {
                    $("#contenedor2").modal('hide');
                    $("#" + _table).append("<tr><td><span class='btnRemoveEmail btn-xs btn btn-danger fa fa-minus-circle' title='Quitar correo'></span>&nbsp;&nbsp;<span class='correo'>" + data.correo + "</span></td></tr>");
                }
                
                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
        
    });

    

});
