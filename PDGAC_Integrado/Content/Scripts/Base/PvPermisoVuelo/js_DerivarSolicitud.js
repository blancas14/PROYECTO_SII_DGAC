$(document).ready(function () {
    if ($("#CANTIDAD_DERIVACIONES").val().trim() == "0") {
        $("#XID_PV_AREA_EVALUACION").css({ "width": "100%", "height": "auto", "margin-bottom": "0.5rem" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                else {
                    if ($.trim($("#XID_PV_AREA_EVALUACION").data("kendoComboBox").value()) != "" && $("#XID_PV_AREA_EVALUACION").data("kendoComboBox").value() != null) {
                        var idAreaEvaluacion = $.trim($("#XID_PV_AREA_EVALUACION").data("kendoComboBox").value());
                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/PvPermisoVuelo/ListaColaboradores',
                            type: 'POST',
                            data: JSON.stringify({ idAreaEvaluacion: idAreaEvaluacion }),
                            beforeSend: function () {
                                var comboBox = $("#XID_PV_AUTOR_EVALUACION").data("kendoComboBox");
                                if (comboBox) {
                                    comboBox.value('');
                                    comboBox.dataSource.data([]);
                                }
                            },
                            success: function (JsonResponse) {
                                data = JsonResponse.l_Colaboradores;
                                //console.log(JsonResponse.l_Colaboradores);
                                console.log(data);
                                if (data.length == 0) {
                                    $("#XID_PV_AUTOR_EVALUACION").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                        placeholder: "[LA LISTA DE COLABORADORES EN ESTA AREA SE ENCUENTRA VACIA, POR FAVOR ELIJA OTRA AREA]"
                                    });
                                } else {
                                    $("#XID_PV_AUTOR_EVALUACION").css({ "width": "100%", "height": "auto" }).kendoComboBox({
                                        placeholder: "[SELECCIONE]",
                                        dataTextField: "NOMBRE_EVALUADOR",
                                        dataValueField: "XID_PV_AUTOR_EVALUACION",
                                        dataSource: data
                                    });
                                }
                            }
                        }).fail(function (jqxhr, textStatus, error) {
                            var err = textStatus + ', ' + error;
                            //console.log("Request Failed: " + err);
                        });
                        console.log(idAreaEvaluacion);
                    }
                }
            },
        });

        $("#XID_PV_ITEM_EVALUACION").css({ "width": "100%", "height": "auto", "margin-bottom": "0.5rem" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        $("#XID_PV_AUTOR_EVALUACION").css({ "width": "100%", "height": "auto", "margin-bottom": "0.5rem" }).kendoComboBox({
            placeholder: "[SELECCIONE]",
            dataTextField: "text",
            dataValueField: "value",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        var maxLength = 950;
        $('#OBSERVACION_DERIVACION').keyup(function () {
            var length = $(this).val().length;
            var length = maxLength - length;
            $('#charsObs').text(length + ' caracteres restantes');
        });

        $("#gridDerivacion").kendoGrid({
            columns: [
                { field: "XID_PV_AREA_EVALUACION" },
                { field: "AREA_EVALUACION" },
                { field: "XID_PV_ITEM_EVALUACION" },
                { field: "ITEM_EVALUACION" },
                { field: "XID_USUARIO_DESTINO" },
                { field: "AUTOR_EVALUACION" },
                { field: "OBSERVACION_DERIVACION" },
                {
                    template: `<button type="button" class="btn btn-danger"  onclick="deleteDerivacion('#: XID_PV_AREA_EVALUACION #', '#: XID_PV_ITEM_EVALUACION #', '#: XID_USUARIO_DESTINO #')"><i class="fa fa-trash"></i></button>`,
                    width: "60px"
                }
            ],
        });

        if ($("#gridDerivacion")) {
            $("#gridDerivacion").data("kendoGrid").hideColumn("XID_PV_AREA_EVALUACION");
            $("#gridDerivacion").data("kendoGrid").hideColumn("XID_PV_ITEM_EVALUACION");
            $("#gridDerivacion").data("kendoGrid").hideColumn("XID_USUARIO_DESTINO");
        }       

        $("#btnAddDerivacion").click(function (e) {
            var grid = $("#gridDerivacion").data("kendoGrid");
            if (grid) {
                var dataSource = grid.dataSource;
                var data = dataSource.data();
                var xidPvAreaEvaluacion = $("#XID_PV_AREA_EVALUACION").data("kendoComboBox").value();
                var areaEvaluacion = $("#XID_PV_AREA_EVALUACION").data("kendoComboBox").text();
                var xidPvItemEvaluacion = $("#XID_PV_ITEM_EVALUACION").data("kendoComboBox").value();
                var itemEvaluacion = $("#XID_PV_ITEM_EVALUACION").data("kendoComboBox").text();
                var xidPvAutorEvaluacion = $("#XID_PV_AUTOR_EVALUACION").data("kendoComboBox").value();
                var autorEvaluacion = $("#XID_PV_AUTOR_EVALUACION").data("kendoComboBox").text();
                var observacionDerivacion = $("#OBSERVACION_DERIVACION").val().toUpperCase().trim();

                var errores = [];

                if (!xidPvAreaEvaluacion)
                    errores.push("<li>Seleccione un área de evaluación.</li>");
                if (!xidPvItemEvaluacion)
                    errores.push("<li>Seleccione un aspecto a Evaluar.</li>");
                if (!xidPvAutorEvaluacion)
                    errores.push("<li>Seleccione una persona a derivar.</li>");
                if (!observacionDerivacion)
                    errores.push("<li>Debe ingresar una observación.</li>");

                if (errores.length > 0) {
                    var mensajeError = "<strong>Se detectaron los siguientes errores:<ul>" + errores.join("") + "</ul></strong>";
                    return divErrDerivacion(mensajeError, "text-danger");
                }

                for (var i = 0; i < data.length; i++) {
                    if (data[i].XID_PV_AREA_EVALUACION == xidPvAreaEvaluacion && data[i].XID_PV_ITEM_EVALUACION == xidPvItemEvaluacion && data[i].XID_USUARIO_DESTINO == xidPvAutorEvaluacion) {
                        bootbox.alert('<h4 class="text-center">Ya existe esta derivación en la tabla</h4>');
                        return;
                    }
                }

                dataSource.insert(data.length, {
                    XID_PV_AREA_EVALUACION: xidPvAreaEvaluacion,
                    AREA_EVALUACION: areaEvaluacion,
                    XID_PV_ITEM_EVALUACION: xidPvItemEvaluacion,
                    ITEM_EVALUACION: itemEvaluacion,
                    XID_USUARIO_DESTINO: xidPvAutorEvaluacion,
                    AUTOR_EVALUACION: autorEvaluacion,
                    OBSERVACION_DERIVACION: observacionDerivacion
                });

                divErrDerivacion("");
                limpiarDerivacion();
            }
        });
    }

    var cantDerivaciones = $("#CANTIDAD_DERIVACIONES").val();
    if (cantDerivaciones > 0) {
        for (let i = 1; i <= cantDerivaciones; i++) {       
            $("#docRptaDerivacion_" + i).click(function () {
                var nombreFile = $(this).data('nombre-file');
                var url = $(this).data('url') + '?TIPO_AMBITO=' + $("#XID_TIPO_AMBITO").val().trim() + '&FILE=' + encodeURIComponent(nombreFile);
                window.open(url);
            });
        }
    }
});

function deleteDerivacion(xidPvAreaEvaluacion, xidPvItemEvaluacion, xidPvAutorEvaluacion) {
    console.log('origen destino');
    var grid = $("#gridDerivacion").data("kendoGrid");
    if (grid) {
        var dataSource = grid.dataSource;
        var data = dataSource.data();

        for (var i = 0; i < data.length; i++) {
            if (data[i].XID_PV_AREA_EVALUACION == xidPvAreaEvaluacion && data[i].XID_PV_ITEM_EVALUACION == xidPvItemEvaluacion && data[i].XID_USUARIO_DESTINO == xidPvAutorEvaluacion) dataSource.remove(data[i]);
        }
    }
}

function divErrDerivacion(err, color) {
    if (err == "") {
        $("#divErrDerivacion").html(err);
        $("#divErrDerivacion").hide();
        return;
    }

    $("#divErrDerivacion").removeClass("text-danger text-success");
    $("#divErrDerivacion").html(err);
    $("#divErrDerivacion").show();
    $("#divErrDerivacion").addClass(color);
}
function limpiarDerivacion() {
    $("#XID_PV_AREA_EVALUACION").data("kendoComboBox").value("");
    $("#XID_PV_ITEM_EVALUACION").data("kendoComboBox").value("");
    $("#XID_PV_AUTOR_EVALUACION").data("kendoComboBox").value("");
    $("#OBSERVACION_DERIVACION").val("");
}

function validDatosDerivacion() {
    $(".valError").removeClass("valError");
    divErrDerivacion('');
    var gridDerivacion = $("#gridDerivacion").data("kendoGrid");
    var objData = [];
    var flg = true;

    if (!gridDerivacion || gridDerivacion.dataSource.total() === 0) {
        flg = false;
        var errorMessage = "Debe ingresar al menos una derivación.";
        objData.push({ "gridDerivacion": [{ ErrorMessage: errorMessage }] });
    }
    if (flg) {
        $("#divErrorDerivacion").hide();
    }
    else {
        $("#divErrorDerivacion").html('<strong>No se puede derivar</strong><ul id="ulListaErrorDerivacion"></ul>');
        errorAddJS("divErrorDerivacion", "ulListaErrorDerivacion", objData)
    }
    return flg;
}

$("#btnSendDerivacion").bind("click", function () {
    var urlDeRetorno = ($("#TIPO_AMBITO").val().trim() == "INTERNACIONAL") ? "/PvPermisoVuelo/BandejaPVI" : "/PvPermisoVuelo/BandejaPVN";
    if (validDatosDerivacion()) {
        bootbox.confirm("¿Está seguro de realizar la derivación?", function (result) {
            if (result) {
                var o_GENM_PV_SOLICITUD_PERMISO = {
                    XID_PV_SOLICITUD_PERMISO: $("#XID_PV_SOLICITUD_PERMISO").val().trim(),
                    L_GENM_PV_DERIVAR_SOLICITUD: $("#gridDerivacion").data("kendoGrid").dataSource.data()
                };

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/PvPermisoVuelo/SaveDerivacionSolicitud',
                    type: 'POST',
                    data: JSON.stringify({
                        obj_GENM_PV_SOLICITUD_PERMISO: o_GENM_PV_SOLICITUD_PERMISO,
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorDerivacion", "ulListaErrorDerivacion", data.errores);
                        } else {
                            bootbox.alert({
                                message: '<h4 class="text-center">Se ha derivado la documentación con éxito.</h4>',
                                callback: function () {
                                    bloquoteObject();
                                    window.location = urlDeRetorno;
                                }
                            });
                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });
            }
        });
    }
});