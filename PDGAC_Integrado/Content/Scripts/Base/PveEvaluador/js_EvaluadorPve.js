$(function () {
    $FRMSAVEEVALUADORPVE = $("#frmSaveEvaluadorPve");

    $("#ID_TIPO_EVALUADOR_PVE", $FRMSAVEEVALUADORPVE).css("width", "100%").kendoDropDownList();

    $("#NOMBRE_COMPLETO", $FRMSAVEEVALUADORPVE).css("width", "100%").kendoAutoComplete({
        filter: "contains",
        dataTextField: "NOMBRE_COMPLETO",
        minLength: 3,
        dataSource: {
            type: "json",
            serverFiltering: true,
            transport: {
                read: "/PveEvaluador/AjaxSelectTrabajador",
                parameterMap: function (options, operation) {
                    return {
                        NOMBRE_COMPLETO: options.filter.filters[0].value
                    };
                }
            }
        },
        change: function (e) {
            var selectedValue = this.value();

            $("#XID_TRABAJADOR", $FRMSAVEEVALUADORPVE).val("");

            $.each(this.dataSource.view(), function (index, item) {
                if (selectedValue.toUpperCase() == item.NOMBRE_COMPLETO.toUpperCase()) {
                    $("#XID_TRABAJADOR", $FRMSAVEEVALUADORPVE).val(item.XID_TRABAJADOR);
                }
            });

            !$("#XID_TRABAJADOR", $FRMSAVEEVALUADORPVE).val() && this.value("");
        }
    });

    $("#frmSaveEvaluadorPve").submit(function (e) {
        e.preventDefault();

        var objData = {
            XID_EVALUADOR_PVE: $("#XID_EVALUADOR_PVE", this).val(),
            XID_TRABAJADOR: $("#XID_TRABAJADOR", this).val(),
            ID_TIPO_EVALUADOR_PVE: $("#ID_TIPO_EVALUADOR_PVE", this).intVal(),
            FLG_BLOQUEADO: $("#FLG_BLOQUEADO", this).is(":checked"),
            FLG_ESTADO: $("#FLG_ESTADO", this).is(":checked")
        };

        $.ajax({
            type: "POST",
            dataType: "json",
            url: "/PveEvaluador/AjaxSaveEvaluadorPve",
            data: objData,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                if (!data.Rpta) {
                    showErrorModelState("frmSaveEvaluadorPve", data.Errors);
                } else {
                    buildGridEvaluadorPve();
                    $("#contenedor").modal("hide");
                }
                desbloqObject();
            }
        });
    });
});