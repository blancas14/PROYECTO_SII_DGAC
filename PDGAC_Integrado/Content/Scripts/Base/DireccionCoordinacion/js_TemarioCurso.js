$(document).ready(function () {

    $('#FLG_HORAS').bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });

    $("#MINUTOS").autoNumeric('init', { vMin: 0, vMax: 59, aSep: '' });

    if (!$("#FLG_HORAS").prop("checked")) {
        $("#HORAS").prop("disabled", true);
        $("#MINUTOS").prop("disabled", true);
    }

    if ($.trim($("#HORAS").val()) == "0")
        $("#HORAS").val('')
    if ($.trim($("#MINUTOS").val()) == "0")
        $("#MINUTOS").val('')

    $("#FLG_HORAS").change(function () {
        if ($(this).prop("checked") == true) {
            $("#HORAS").prop("disabled", false);
            $("#MINUTOS").prop("disabled", false);
        } else {
            $("#HORAS").prop("disabled", true);
            $("#MINUTOS").prop("disabled", true);
        }
        $('#HORAS').val('');
        $("#MINUTOS").val('')
        $('#HORAS').focus();
    });

    /*
    $("#XID_CONDICION_TEMA").css("width", "100%").kendoComboBox({
        template: '<span class="order-id">#= OrderID #</span> #= ShipName #, #= ShipCountry #',
        placeholder: "[SELECCIONE]",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CONDICION_TEMA",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });
    */
    CargaCondicionTema();

    var maxLength = 1500;
    $('#TEMARIO').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#chars').text(length + ' caracteres restantes');
    });



    $("#btnRegistrarTemario").bind("click", function () {

        var T_GEND_CURSO_ESPECIALIDAD = {
            XID_DPROGRAMA_ESPECIALIDAD: $('input[name="RbtnCursos"]:checked').val(),
            XID_CURSO_ESPECIALIDAD: $("#XID_CURSO_ESPECIALIDAD").val().trim(),
            DESCRIPCION: $("#DESCRIPCION").val().trim(),
            TEMARIO: $("#TEMARIO").val().trim(),
            XID_CONDICION_TEMA: $("#XID_CONDICION_TEMA").data("kendoComboBox").value(),
            FLG_HORAS: $('#FLG_HORAS').is(':checked') == true ? true : false,
            HORAS: $("#HORAS").val().trim(),
            MINUTOS: $("#MINUTOS").val().trim()
        }

        
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/DireccionCoordinacion/SaveTemario',
            type: 'POST',
            data: JSON.stringify({ obj_GEND_CURSO_ESPECIALIDAD: T_GEND_CURSO_ESPECIALIDAD }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorTemario", "ulListaErrorTemario", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    CargaDatail_Temario($('input[name="RbtnCursos"]:checked').val())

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



function CargaCondicionTema() {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/DireccionCoordinacion/ListarCondicionTema",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objDescripcion: "", page: 1, pageSize: 99 });
            }
        },
        schema: {
            data: "l_MAE_CONDICION_TEMA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_CONDICION_TEMA: { type: "string" },
                    DESCRIPCION: { type: "string" },
                    COLOR: { type: "string" }

                }
            }
        }
    });

    $("#XID_CONDICION_TEMA").css("width", "100%").kendoComboBox({
        filter: "contains",
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_CONDICION_TEMA",
        template: '<span style="background-color: #= COLOR#;" class="badge">&nbsp;</span>  #= DESCRIPCION #',
        dataSource: dataSource
    });
}