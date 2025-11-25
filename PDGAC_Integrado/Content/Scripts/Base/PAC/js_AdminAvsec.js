$(function () {

    $("#txtIdPersonaJuridica").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#txtNumeroNotificacion").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#txtAnio").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');

                var lObjeto = [];
                var multiselect = $("#txtNumeroNotificacion").data("kendoComboBox");
                multiselect.setDataSource(lObjeto);
                multiselect.value([]);

            } else {
                if ($.trim($("#txtAnio").data("kendoComboBox").value()) != "" && $("#txtAnio").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/PAC/GetNroOficio',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Persona_Juridica: $("#txtIdPersonaJuridica").val(),
                            Id_Ano: $("#txtAnio").val()
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {
                            console.log(data);
                            if (!data.rpta) {
                                errorAddModelo("divError", "ulListaError", data.errores);
                            } else {

                                var l_T_Genm_Oficio = data.data;

                                var lObjeto = [];
                                $.each(l_T_Genm_Oficio, function (index, value) {
                                    var oOficio = {
                                        value: value.ID_OFICIO_INSPECCION,
                                        text: value.NUM_OFICIO
                                    }
                                    lObjeto.push(oOficio);
                                });


                                var multiselect = $("#txtNumeroNotificacion").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {

                    var lObjeto = [];
                    var multiselect = $("#txtNumeroNotificacion").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    CargargridNotificacion();

    $("#frmNotificacion").submit(function (e) {
        e.preventDefault();
        CargargridNotificacion();
    });

    $("#btnAddRegistro").click(function () {

        var dataDetalle = $("#gridNotificacion").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/PAC/ReviPacAvsec';

            var url = urlx + '?Index=' + itemDatadetalle.XID_OFICIO_INSPECCION;

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });


    $("#btnVerRegistro").click(function () {


        var dataDetalle = $("#gridNotificacion").data("kendoGrid");
        var itemDatadetalle = dataDetalle.dataItem(dataDetalle.select());
        if (itemDatadetalle != undefined) {

            var urlx = '/PlanAccionSSP/Index';

            var url = urlx + '?Index=' + itemDatadetalle.XID_NOTIFICACION_FO;

            window.location = url;

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }

    });

    $("#gridNotificacion").on("click", ".k-grid-VerSuceso", function (e) {
        e.preventDefault();

        var grid = $("#gridNotificacion").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        modalAjaxRequestGet("/NotificacionFO/VerNotificacion", "", "", "Index=" + dataItem.XID_NOTIFICACION_FO);

    });

});


function CargargridNotificacion() {
    $("#gridNotificacion").html("");

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                dataType: "json",
                url: "/PAC/ListarOficioAvsec"
            },
            parameterMap: function (options, operation) {
                return {
                    Id_Ano: $("#txtAnio").val(),
                    Id_Oficio: $("#txtNumeroNotificacion").val(),
                    Id_Persona_Juridica: $("#txtIdPersonaJuridica").val(),
                    NumPag: options.page,
                    CantRegxPag: options.pageSize
                };
            }
        },
        schema: {
            data: "l_Data",
            total: "TotalVirtual",
            model: {
                fields: {
                    XID_OFICIO_INSPECCION: { type: "string" },
                    DESC_ANIO: { type: "string" },
                    NUMERO_OFICIO_COMPLETO: { type: "string" },
                    XFECHA_OFICIO: { type: "string" },
                    ID_ESTADO_PAC_DS: { type: "string" },
                    DESC_ESTADO_PAC: { type: "string" },
                    ANO_GENERADO_PAC: { type: "string" },
                    NUM_GENERADO_PAC: { type: "string" },
                    ABREV_FECHA: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true
    });

    $("#gridNotificacion").kendoGrid({
        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        columnResizeHandleWidth: 10,
        resizable: true,
        selectable: "simple",
        columns: [
            {
                field: "XID_OFICIO_INSPECCION",
                title: "XID_OFICIO_INSPECCION",
                hidden: true
            }, {
                title: "NÚMERO OFICIO",
                template: function (dataItem) {
                    return dataItem.DESC_ANIO + "-" + dataItem.NUMERO_OFICIO_COMPLETO;
                },
                flex: 1
            }, {
                field: "DESC_ANIO",
                title: "AÑO",
                flex: 1,
                hidden: true
            }, {
                field: "NUMERO_OFICIO_COMPLETO",
                title: "NÚMERO",
                flex: 1,
                hidden: true
            }, {
                field: "XFECHA_OFICIO",
                title: "FECHA OFICIO",
                flex: 1
            }, {
                title: "NÚMERO PAC",
                template: function (dataItem) {
                    return dataItem.NUM_GENERADO_PAC + "-" + dataItem.ANO_GENERADO_PAC;
                },
                flex: 1
            }, {
                field: "DESC_ESTADO_PAC",
                title: "SITUACIÓN PAC",
                headerAttributes: {
                    style: "vertical-align: middle;"
                },
                template: function (dataItem) {
                    var claseCSS = '';
                    var fecha_aprueba = '';

                    if (dataItem.ID_ESTADO_PAC_DS === "1") {
                        fecha_aprueba = dataItem.ABREV_FECHA;
                        claseCSS = 'badge badge-finalizado';

                    } else if (dataItem.ID_ESTADO_PAC_DS === "3") {
                        fecha_aprueba = 'Fecha Envío:' + dataItem.ABREV_FECHA;
                        claseCSS = 'badge badge-derivado';
                    } else if (dataItem.ID_ESTADO_PAC_DS === "4") {
                        fecha_aprueba = 'Fecha Envío:' + dataItem.ABREV_FECHA;
                        claseCSS = 'badge badge-derivado';
                    } else {
                        fecha_aprueba = '';
                        claseCSS = '';
                    }
                    return '<div style="text-align: center;"><span class="' + claseCSS + '">' + dataItem.DESC_ESTADO_PAC + '</span ></br><span class="' + claseCSS + '">' + fecha_aprueba + '</span></div>';
                },
                flex: 1
            }, {
                title: "<div align=center>...</div>",
                template: function (dataItem) {
                    if (dataItem.ID_ESTADO_PAC_DS === "1") {
                        return "<div align=center> " +
                            "<a class='btn btn-default btn-xs k-grid-VerPAC' target='_blank' href='/PAC/_DownloadFileMain?Index=" + dataItem.XID_OFICIO_INSPECCION + "' data-toggle='tooltip' data-placement='bottom' title='PAC'><i class='fa fa-file-pdf-o'></i></a>" +
                            "</div>";
                    } else {
                        return "";
                    }

                },
                width: 90
            }]
    });
}
