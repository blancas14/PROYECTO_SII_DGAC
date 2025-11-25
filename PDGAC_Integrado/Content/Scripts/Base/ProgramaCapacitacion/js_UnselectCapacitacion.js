$(document).ready(function () {

    $(window).load(function () {

    });

    var maxLength = 250;
    $('#OBSERVACION').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });

    $("#GuardarUnselect").on("click", function () {
        var ListBandeja_Cat = [];

        var grid = $("#div_GridCursosCat>div").data("kendoGrid");
        var selectedRows = $(".k-state-selected", "#div_GridCursosCat");
        var selectedItem = grid.dataItem(selectedRows[0]);

        if (selectedItem != undefined) {

            $.each(checkedIds_Cat, function (index, item) {

                var T_GENM_CAPACITACION_PERSONAL = {
                    ID_CAPACITACION_PERSONAL: 0,
                    XID_CAPACITACION_PERSONAL: item.XID_CAPACITACION_PERSONAL
                }
                ListBandeja_Cat.push(T_GENM_CAPACITACION_PERSONAL);
            });

            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/ProgramaCapacitacion/SaveUnselectCat',
                type: 'POST',
                data: JSON.stringify({
                    ListBandeja_Cat: ListBandeja_Cat,
                    XID_TRABAJADOR: $("#XID_TRABAJADOR").val(),
                    OBSERVACION: $("#OBSERVACION").val()
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorUnselect", "ulListaErrorUnselect", data.errores);
                    } else {

                        $("#contenedor").modal('hide');
                        Refresh_Grids();
                    }

                    desbloqObject();

                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log("Request Failed: " + err);
                desbloqObject();
            });
            
        }
        else {
            bootbox.alert("Seleccione almenos un curso");
        }

    });

});