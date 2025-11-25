$(document).ready(function () {

    //CargarMes();
    //CargarAnio();
    $("#XTIPO_SITU").kendoComboBox({
        placeholder: "[SITUACION]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#txtMesParteAeronave").kendoComboBox({
        placeholder: "[MES]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            gridHistoricoParteMensualAeronave();
        },
    });


    $("#txtAnioParteAeronave").kendoComboBox({
        placeholder: "[AÑO]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            gridHistoricoParteMensualAeronave();
        },
    });

    gridHistoricoParteMensualAeronave();


    $("#btnBuscarParteAeronave").click(function () {
        gridHistoricoParteMensualAeronave();

    });

    $("#btnLimpiarParteAeronave").click(function () {
        $("#XTIPO_SITU").data("kendoComboBox").value('');
        $("#txtMesParteAeronave").data("kendoComboBox").value('');
        $("#txtAnioParteAeronave").data("kendoComboBox").value('');
        gridHistoricoParteMensualAeronave();
    });

    $("#NuevoParqueAeronave").click(function () {


        var AERONAVEHISTORICO = $('#XAERONAVE_PA_HISTORICO').val();


        var url = $(this).attr('data-url') + '?Index=' + AERONAVEHISTORICO;
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });

    });


    $("#btnEliminarParteAeronave").click(function () {
        var dataDetalleParteAeronave = $("#gridHistoricoParteMensualAeronave").data("kendoGrid");
        var itemDataParteAeronave = dataDetalleParteAeronave.dataItem(dataDetalleParteAeronave.select());
        if (itemDataParteAeronave != undefined) {
            var flg_remove = itemDataParteAeronave.FLG_EDITAR

            if(flg_remove=='1')
            {


                bootbox.confirm("Esta seguro de Eliminar el Parte Mensual?", function (result) {
                    if (result) {

                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/AeronaveParteMensualPADM/DeleteParte',
                            type: 'POST',
                            data: JSON.stringify({ xid_parte_AeronavePA: itemDataParteAeronave.XPARTE_AERONAVE_PA }),
                            beforeSend: function () {
                                bloquoteObject();
                            },
                            success: function (data) {

                                console.log(data);
                                if (!data.rpta) {
                                    errorAddModelo("divErrorParte", "ulListaErrorParte", data.errores);
                                } else {

                                    gridHistoricoParteMensualAeronave();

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
            else {
                bootbox.alert("No puede eliminar dicho Parte Mensual");
            }


        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });


    $("#ModifyParqueAeronave").click(function () {

        var AERONAVEHISTORICO = $('#XAERONAVE_PA_HISTORICO').val();

        var dataDetalleParteAeronave = $("#gridHistoricoParteMensualAeronave").data("kendoGrid");
        var itemDataParteAeronave = dataDetalleParteAeronave.dataItem(dataDetalleParteAeronave.select());
        if (itemDataParteAeronave != undefined) {

            var IDMOTORAERONAVEPA = $('#XMOTOR_AERONAVE_PA').val();

            var url = $(this).attr('data-url') + '?Index=' + AERONAVEHISTORICO + '&ParteAeronave=' + itemDataParteAeronave.XPARTE_AERONAVE_PA + '&flg_editar=' + itemDataParteAeronave.FLG_EDITAR;
            var divModal = $(this).attr('data-div');
            var divContenedor = $(this).attr('data-contenedor');

            var seccionModal = ".seccionModal";
            var seccionContenedor = ".contenedor";

            if (divModal) {
                seccionModal = "#" + divModal;
            }

            if (divContenedor) {
                seccionContenedor = "#" + divContenedor;
            }

            $.ajax({
                url: url,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        }
        else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });




});


function gridHistoricoParteMensualAeronave() {

    $("#gridHistoricoParteMensualAeronave").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/AeronaveParteMensualPADM/ListarParteAeronaveHistorico",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objCONTREGISTRO: $('#XCONTREGISTRO').val(), objSITUACION: $('#XTIPO_SITU').val(), objMES: $('#txtMesParteAeronave').val(), objAnio: $('#txtAnioParteAeronave').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_Genm_Parte_Aeronave_PA",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XPARTE_AERONAVE_PA: { type: "string" },
                    XAERONAVE_PA: { type: "string" },
                    XCONTREGISTRO: { type: "string" },
                    XFECHA_INFORMACION: { type: "string" },
                    SITUACION_AERONAVE: { type: "string" },
                    XHORA_FECHA_TURM: { type: "string" },
                    HTOTAL_GENERAL_ANT: { type: "string" },
                    HTOTAL_MES: { type: "string" },
                    HTOTAL_ACUMULADO: { type: "string" },
                    HLIMITE_OVERHAUL: { type: "string" },
                    HULTIMO_LIMITE_OVERHAUL: { type: "string" },
                    HDISP_OPERACION: { type: "string" },
                    HORA_OBSERVACION: { type: "string" },
                    XCICLO_FECHA_TURM: { type: "string" },
                    CICLO_TOTAL_ANTERIOR: { type: "string" },
                    CICLO_HORA_MES: { type: "string" },
                    CICLO_TOTAL_ACUMULADO: { type: "string" },
                    CICLO_LIMITE_OH: { type: "string" },
                    CICLO_ULTIMO_OH: { type: "string" },
                    CICLO_OPERACION: { type: "string" },
                    CICLO_OBSERVACION: { type: "string" },
                    FLG_EDITAR: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridHistoricoParteMensualAeronave").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        selectable: "multiple",
        //height: 400,
        columns: [
        {
            title: "<div align=center><b>GENERAL</b></div>",
            columns: [
                {
                    field: "XPARTE_AERONAVE_PA",
                    width: 90,
                    title: "ID_PARTE_AERONAVE_PA",
                    hidden: true
                }, {
                    field: "XAERONAVE_PA",
                    width: 90,
                    title: "ID_AERONAVE_PA",
                    hidden: true
                }, {
                    field: "XCONTREGISTRO",
                    width: 90,
                    title: "ID_CONTREGISTRO",
                    hidden: true
                }, {
                    field: "XFECHA_INFORMACION",
                    title: "<div align=center><b>FECHA INFOR.</b></div>",
                    width: 150
                }, {
                    field: "SITUACION_AERONAVE",
                    width: 250,
                    title: "<div align=center><b>SITUACIÓN</b></div>"
                }]

        }, {
            title: "<div align=center><b>HORAS</b></div>",
            columns: [

            {
                field: "XHORA_FECHA_TURM",
                title: "<div align=center><b>FECHA T.U.R.M.</b></div>",
                width: 150
            }, {
                field: "HTOTAL_GENERAL_ANT",
                title: "<div align=center><b>TOTAL GRAL. ANTERIOR</b></div>",
                width: 150
            }, {
                field: "HTOTAL_MES",
                title: "<div align=center><b>TOTAL EN EL MES</b></div>",
                width: 150
            }, {
                field: "HTOTAL_ACUMULADO",
                title: "<div align=center><b>TOTAL ACUMULADO</b></div>",
                width: 150
            }, {
                field: "HLIMITE_OVERHAUL",
                title: "<div align=center><b>LÍMITE OVERHAUL</b></div>",
                width: 150
            }, {
                field: "HULTIMO_LIMITE_OVERHAUL",
                title: "<div align=center><b>DESDE ULT. OVERHAUL</b></div>",
                width: 150
            }, {
                field: "HDISP_OPERACION",
                title: "<div align=center><b>DISP. OPER.</b></div>",
                width: 150
            }, {
                field: "HORA_OBSERVACION",
                title: "<div align=center><b>OBSERVACIÓN</b></div>",
                width: 150
            }]
        }, {
            title: "<div align=center><b>CICLOS</b></div>",
            columns: [


            {
                field: "XCICLO_FECHA_TURM",
                title: "<div align=center><b>FECHA T.U.R.M.</b></div>",
                width: 150
            }, {
                field: "CICLO_TOTAL_ANTERIOR",
                title: "<div align=center><b>TOTAL GRAL. ANTERIOR</b></div>",
                width: 150
            }, {
                field: "CICLO_HORA_MES",
                title: "<div align=center><b>TOTAL EN EL MES</b></div>",
                width: 150
            }, {
                field: "CICLO_TOTAL_ACUMULADO",
                title: "<div align=center><b>TOTAL ACUMULADO</b></div>",
                width: 150
            }, {
                field: "CICLO_LIMITE_OH",
                title: "<div align=center><b>LÍMITE OVERHAUL</b></div>",
                width: 150
            }, {
                field: "CICLO_ULTIMO_OH",
                title: "<div align=center><b>DESDE ULT. OVERHAUL</b></div>",
                width: 150
            }, {
                field: "CICLO_OPERACION",
                title: "<div align=center><b>DISP. OPER.</b></div>",
                width: 150
            }, {
                field: "CICLO_OBSERVACION",
                title: "<div align=center><b>OBSERVACIÓN</b></div>",
                width: 150
            }, {
                field: "FLG_EDITAR",
                title: "<div align=center><b>FLG_EDITAR</b></div>",
                hidden: true,
                width: 150
            }]
        }]
    }).data("kendoGrid");

}

