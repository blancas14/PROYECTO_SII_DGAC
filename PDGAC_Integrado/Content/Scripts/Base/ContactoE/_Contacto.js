$(document).ready(function () {

    $("#XCARGO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    var Contacto = $("#XCONTACTO_PJ").val().trim();
    if (Contacto == "") {
    } else {
        $("#seccionBusqueda").hide();
        $("#txtBuscarNombreCompleto").removeAttr("readonly").attr("readonly", "readonly");
    }



    $("#btnAsignarContacto").click(function (e) {
        bootbox.confirm("¿Desea grabar los datos del contacto?", function (res) {
            if (res) {
                var oContacto = {
                    XCONTACTO: $("#XCONTACTO_PJ").val(),
                    XPERSONA_NATURAL: $("#XPERSONA_NATURAL").val(),
                    XPERSONA_JURIDICA: $("#XPERSONA_JURIDICA").val(),
                    XCARGO: $("#XCARGO").data("kendoComboBox").value(),
                    FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                    ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
                    FEC_REG: $("#FEC_REG").val(),
                    ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
                    FEC_ACT: $("#FEC_ACT").val()
                };

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/Contacto/SaveContacto',
                    type: 'POST',
                    data: JSON.stringify({ oContacto: oContacto }),
                    beforeSend: function () {

                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorContacto", "ulListaErrorContacto", data.errores);
                        } else {
                            //$("#frmContacto").submit();
                            var flg_result = $("#FLG_RESULT").val();
                            var pj = $("#XPERSONA_JURIDICA").val();
                            console.log(flg_result);
                            console.log(pj);

                            if (flg_result == "true") {
                                CargarContacto(pj);
                            } else {
                                cargarGridContacto();
                                $("[data-dismiss=modal]").trigger({ type: "click" });
                            }



                        }
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                });

            }
        });
    });

});

$('#txtBuscarNombreCompleto').typeahead({
    source: function (query, process) {
        if (query.length > 2) {
            return $.getJSON(
                '/Contacto/ListarPersonas',
                { filtro: query },
                function (data) {
                    var dato = [];
                    $.each(data.l_Autocomplete, function (index, item) {
                        dato.push({
                            label: item.label,
                            value: item.value
                        });

                    });
                    return process(dato);

                });
        }
    },

    displayText: function (item) { return item.label; },
    updater: function (item) {
        //Guardar el valor en hidden 
        console.log("'" + item.value + "' selected.");
        $("#XPERSONA_NATURAL").val(item.value);
        var tipo = "contacto";
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/Contacto/Detalle_Persona_Natural',
            type: 'POST',
            data: JSON.stringify({ PersonaNatural: $("#XPERSONA_NATURAL").val().trim(), tipo: tipo }),// { PersonaNatural: $("#XPERSONA_NATURAL").val().trim() },
            beforeSend: function () {
                //bloquoteModal('frmCiudad');
            },
            success: function (JsonResponse) {
                var data = JsonResponse.l_PersonaNatural;
                console.log(data);
                $("#APELLIDO_PATERNO_CONTACTO").val(data[0].APELLIDO_PATERNO);
                $("#APELLIDO_MATERNO_CONTACTO").val(data[0].APELLIDO_MATERNO);
                $("#NOMBRES_CONTACTO").val(data[0].NOMBRE);
                $("#NUMERO_DOCUMENTO_CONTACTO").val(data[0].NUMERO_DOCUMENTO);
                $("#TIPO_DOCUMENTO_CONTACTO").val(data[0].TIPO_DOCUMENTO);
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
        });

        return item.label;
    }
});


function cargarGridPersonas() {
    $("#gridPersonas").html('');

    $.ajax({
        datatype: 'json',
        url: '/Contacto/ListarPersonas',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({ objtxtNombres: $('#txtNombres').val(), objtxtApePaterno: $('#txtApePaterno').val(), objtxtApeMaterno: $('#txtApeMaterno').val(), objtxtNro: $('#txtNro').val() }),
        beforeSend: function () {
        },
        success: function (JsonResponse) {
            alert("Hola");
            console.log(JsonResponse);

            var dataSource = new kendo.data.DataSource({
                batch: true,
                pageSize: 20,
                data: JsonResponse.l_GENM_PERSONA_NATURAL,
                schema: {
                    model: {
                        id: "XPERSONANATURAL",
                        fields: {
                            XPERSONANATURAL: { editable: false, nullable: true }
                        }
                    }
                }
            });


            var grid = $("#gridPersonas").kendoGrid({

                dataSource: dataSource,
                pageable: true,
                selectable: true,
                //dataBound: onDataBoundInspector,
                //height: 300,
                columns: [
                    {
                        field: "XPERSONANATURAL",
                        hidden: true
                    }, {
                        field: "NOMBRE",
                        width: 150,
                        title: "<div style='text-align:center;'><strong>NOMBRES</strong></div>"
                    }, {
                        field: "APELLIDO_PATERNO",
                        width: 145,
                        title: "<div style='text-align:center;'><strong>APELLIDO PATERNO</strong></div>"
                    }, {
                        field: "APELLIDO_MATERNO",
                        width: 145,
                        title: "<div style='text-align:center;'><strong>APELLIDO MATERNO</strong></div>",
                    }, {
                        field: "TIPO_DOCUMENTO",
                        width: 120,
                        title: "<div style='text-align:center;'><strong>TIPO DOCUMENTO</strong></div>",
                    }, {
                        field: "NUMERO_DOCUMENTO",
                        width: 110,
                        title: "<div style='text-align:center;'><strong>N° DOCUMENTO</strong></div>",
                    }]
            }).data("kendoGrid");


            //grid.table.on("click", ".checkbox", selectRowInspector);


        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
    });

}

function CargarContacto(pj) {
    $.ajax({
        datatype: 'json',
        url: '/OficioInspeccion/GetContactoPV',
        type: 'POST',
        contentType: "application/json",
        data: JSON.stringify({
            Id_Persona_Juridica: pj
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {

            if (!data.rpta) {
                errorAddModelo("divErrorContacto", "ulListaErrorContacto", data.errores);
            } else {
                var l_T_GENM_PERSONA_JURIDICA = data.data;
                console.log(l_T_GENM_PERSONA_JURIDICA);

                var lObjetoPJ = [];
                var multiselectPJ = $("#XID_CONTACTO").data("kendoComboBox");
                multiselectPJ.setDataSource(lObjetoPJ);
                multiselectPJ.value([]);

                lObjetoPJ.push({
                    value: "",
                    text: "[SELECCIONE]"
                });
                $.each(l_T_GENM_PERSONA_JURIDICA, function (index, value) {
                    var Objeto = {
                        value: value.XCONTACTO,
                        text: value.NOMBRE_COMPLETO
                    }
                    lObjetoPJ.push(Objeto);
                });

                multiselect = $("#XID_CONTACTO").data("kendoComboBox");
                multiselect.setDataSource(lObjetoPJ);
                multiselect.value([]);

                console.log($("#FLG_ASOCIADO").val());
                var flg_asociado = $("#FLG_ASOCIADO").val();
                if (flg_asociado == "0") {
                    $("#contenedor4").modal('hide');

                } else {
                    $("#contenedor3").modal('hide');
                }


            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject();
    });

}