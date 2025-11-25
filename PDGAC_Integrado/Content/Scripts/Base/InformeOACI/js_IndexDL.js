$(document).ready(function () {

    var Id_Seguimiento = $("#ID_SEGUIMIENTO_OACI").val();

    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFileCount: 1,
        showPreview: false,
        browseLabel: '',
        removeLabel: '',
        allowedFileExtensions: ['pdf'],
    });
    /*
    var aaaa = $("#DESC_ANIO").val();
    var mm = $("#ID_MES").val();

    $("#FECHA_INFORME_INICIO").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: new Date(aaaa, mm, 0),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });

    $("#FECHA_INFORME_FINAL").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, parseInt(mm) - 1, 1),
        max: new Date(aaaa, mm, 0),
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });
    */

    $("#FECHA_INFORME_INICIO").css("width", "100%").kendoDatePicker();
    $("#FECHA_INFORME_FINAL").css("width", "100%").kendoDatePicker();

    $("#ID_MES").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_MES").data("kendoComboBox").value()) != "" && $("#ID_MES").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/InformeOACI/GetFechas',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Ano: $.trim($("#DESC_ANIO").val()),
                            Id_Mes: $.trim($("#ID_MES").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorInforme", "ulListaErrorInforme", data.errores);
                            } else {

                                var aaaa = $("#DESC_ANIO").val();
                                var mm = $("#ID_MES").val();

                                $("#FECHA_INFORME_INICIO").css("width", "100%").kendoDatePicker({
                                    min: new Date(aaaa, parseInt(mm) - 1, 1),
                                    max: new Date(aaaa, mm, 0),
                                    change: function (e) {
                                        var dt = e.sender;
                                        var value = dt.value();
                                        if (value === null) {
                                            value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
                                        }

                                        if (value < dt.min()) {
                                            dt.value(dt.min());
                                        } else if (value > dt.max()) {
                                            dt.value(dt.max());
                                        }
                                    }
                                });

                                $("#FECHA_INFORME_FINAL").css("width", "100%").kendoDatePicker({
                                    min: new Date(aaaa, parseInt(mm) - 1, 1),
                                    max: new Date(aaaa, mm, 0),
                                    change: function (e) {
                                        var dt = e.sender;
                                        var value = dt.value();
                                        if (value === null) {
                                            value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
                                        }

                                        if (value < dt.min()) {
                                            dt.value(dt.min());
                                        } else if (value > dt.max()) {
                                            dt.value(dt.max());
                                        }
                                    }
                                });

                                $("#FECHA_INFORME_INICIO").data("kendoDatePicker").value(data.fecha_inicio);
                                $("#FECHA_INFORME_FINAL").data("kendoDatePicker").value(data.fecha_fin);
                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {
                    $("#FECHA_INFORME_INICIO").data("kendoDatePicker").value("");
                    $("#FECHA_INFORME_FINAL").data("kendoDatePicker").value("");
                }
            }
        }
    });

    $("#btnSaveInforme").click(function () {

        if (validaInforme()) {
            //if (validaDatosPasajero()) {
            saveGeneral();
            //}
        }

    });


    $("#btnBack").bind("click", function () {
        url = "/InformeOACI/BandejaDL";
        window.location = url;
    });


    $("#btnAddMeta").click(function () {

        if (validaInforme()) {
            if (validFechasDL()) {

                $("#FECHA_INFORME_INICIO").data("kendoDatePicker").enable(false);
                $("#FECHA_INFORME_FINAL").data("kendoDatePicker").enable(false);
                $("#ID_MES").data("kendoComboBox").enable(false);

                var url = '/InformeOACI/MetaDL';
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
        }


    });

    $("#gridMeta").on("click", ".k-grid-EditarMeta", function (e) {
        e.preventDefault();
        var grid = $("#gridMeta").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));


        var url = '/InformeOACI/MetaDL' + '?Index=' + dataItem.XID_META_OACI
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


    $("#gridMeta").on("click", ".k-grid-RegActividad", function (e) {
        e.preventDefault();
        var grid = $("#gridMeta").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));


        var url = '/InformeOACI/ActividadDL' + '?Index=' + dataItem.XID_META_OACI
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

    $("#gridMeta").on("click", ".k-grid-EliminarMeta", function (e) {
        e.preventDefault();
        var grid = $("#gridMeta").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        console.log(dataItem.XID_META_OACI);

        bootbox.confirm("<b>¿Está seguro de eliminar la meta?</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InformeOACI/EliminarMeta',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_META_OACI }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        //console.log(data.errores[0][1]);

                        if (!data.rpta) {
                            var ar = Object.values(data.errores);
                            bootbox.alert("<b>" + ar[0] + "</>");
                        } else {

                            $('#gridMeta').data('kendoGrid').dataSource.read();
                            $("#gridMeta").data("kendoGrid").refresh();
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

    });

    $("#gridMeta").on("click", ".k-grid-AsignarActividad", function (e) {
        e.preventDefault();
        var grid = $("#gridMeta").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));


        var url = '/InformeOACI/AsignarRespDL' + '?Index=' + dataItem.XID_META_OACI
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

    $("#btnModificarActividad").click(function () {

        var dataDetalle = $("#gridMeta").data("kendoGrid");
        var dataItem = dataDetalle.dataItem(dataDetalle.select());

        if (dataItem != undefined) {
            var url = "/InformeOACI/ActividadDL" + '?Index=' + dataItem.XID_ACTIVIDAD_OACI + '&Id_Seguimiento=' + $("#ID_SEGUIMIENTO_OACI").val();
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
        } else {
            bootbox.alert("Seleccione un registro de la tabla");
        }


    });


    $("#btnVerActividad").click(function () {

        var dataDetalle = $("#gridMeta").data("kendoGrid");
        var dataItem = dataDetalle.dataItem(dataDetalle.select());
        if (dataItem != undefined) {

            var url = "/InformeOACI/ListaActividad";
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
                data: {
                    Index1: dataItem.META + '^' + dataItem.ACTIVIDAD + '^' + dataItem.ENTREGABLE + '^' + dataItem.XFECHA_PROGRAMA,
                    Index2: dataItem.ID_EST_ACTIVIDAD_OACI + '^' + dataItem.XFECHA_CUMPLE + '^' + dataItem.EVIDENCIA + '^' + dataItem.COMENTARIO + '^' + dataItem.DIFICULTAD,
                    Index3: dataItem.XID_ACTIVIDAD_OACI

                },
                dataType: 'html',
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


    if (Id_Seguimiento != 0) {
        //$("#FECHA_INFORME_INICIO").data("kendoDatePicker").enable(false);
        //$("#FECHA_INFORME_FINAL").data("kendoDatePicker").enable(false);
        $("#ID_MES").data("kendoComboBox").enable(false);
    }

    loadMeta();

    $("#btnRptInforme").on("click", function (e) {
        e.preventDefault();

        var In_Id_Informe_Oaci = $('#XID_INFORME_OACI').val();

        var strRuta = "/InformeOACI/RptInformeOaci?"
        strRuta += "In_Id_Informe_Oaci=" + In_Id_Informe_Oaci;

        window.open(strRuta);

    });

});

function loadMeta() {

    $("#gridMeta").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InformeOACI/ListarMetaDL",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({
                    Index: $('#XID_INFORME_OACI').val()
                });
            }
        },
        schema: {
            data: "l_Meta",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_META_OACI: { type: "string" },
                    ITEM: { type: "string" },
                    META: { type: "string" },
                    XFECHA_META_INICIO: { type: "string" },
                    XFECHA_META_FINAL: { type: "string" },
                    FLG_COORDINADOR: { type: "string" },
                    FLG_DIRECTOR: { type: "string" },
                    ID_SEGUIMIENTO: { type: "string" }
                }
            }
        },
        serverFiltering: true,
        serverSorting: true
    });



    var grid = $("#gridMeta").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        detailTemplate: kendo.template($("#template").html()),
        detailInit: detailInit,
        //dataBound: function () {
        //    this.expandRow(this.tbody.find("tr.k-master-row").first());
        //},
        columns: [
            {
                field: "XID_META_OACI",
                title: "XID_META_OACI",
                hidden: true
            }, {
                field: "ITEM",
                title: "N°",
                width: 60
            }, {
                field: "META",
                title: "META",
                flex: 1,
                template: "# if(FLG_DIRECTOR == 1){# #=META# #} " +
                        "else{# #=META# #}#"
            }, {
                field: "XFECHA_META_INICIO",
                title: "F. INICIO",
                width: 100,
                template: "# if(FLG_DIRECTOR == 1){# <span class='divMetaFecha'>#=XFECHA_META_INICIO#</span> #} " +
                        "else{# #=XFECHA_META_INICIO# #}#"
            }, {
                field: "XFECHA_META_FINAL",
                title: "F. FIN",
                width: 100,
                template: "# if(FLG_DIRECTOR == 1){# <span class='divMetaFecha'>#=XFECHA_META_FINAL#</span> #} " +
                        "else{# #=XFECHA_META_FINAL# #}#"
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<div align=center> " +
                          "# if(ID_SEGUIMIENTO == 1){# " +
                          "<a class='btn btn-primary btn-xs k-grid-EditarMeta' data-toggle='tooltip' data-placement='bottom' title='Editar Meta'><i class='fa fa-pencil'></i></a> " +
                          "<a class='btn btn-danger btn-xs k-grid-EliminarMeta' data-toggle='tooltip' data-placement='bottom' title='Eliminar Meta'><i class='fa fa-trash'></i></a> " +
                          "<a class='btn btn-primary btn-xs k-grid-RegActividad' data-toggle='tooltip' data-placement='bottom' title='Registrar Actividad'><i class='fa fa-file-text-o'></i></a> " +
                          "<a class='btn btn-primary btn-xs k-grid-AsignarActividad' data-toggle='tooltip' data-placement='bottom' title='Asignar Actividad'><span class='glyphicon glyphicon-user'></span></a> " +
                          "#} #" +
                          "</div>",
                width: 120
            }
        ]
    }).data("kendoGrid");

}

function detailInit(e) {
    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/InformeOACI/ListarActividad",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: e.data.XID_META_OACI });
            }
        },
        schema: {
            data: "l_Actividad",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_ACTIVIDAD_OACI: { type: "string" },
                    XID_META_OACI: { type: "string" },
                    ITEM: { type: "string" },
                    ACTIVIDAD: { type: "string" },
                    ENTREGABLE: { type: "string" },
                    XFECHA_PROGRAMA: { type: "string" },
                    ID_EST_ACTIVIDAD_OACI: { type: "string" },
                    DESC_ESTADO: { type: "string" },
                    XFECHA_CUMPLE: { type: "string" },
                    EVIDENCIA: { type: "string" },
                    COMENTARIO: { type: "string" },
                    DESC_DIFICULTAD: { type: "string" },
                    ID_SEGUIMIENTO: { type: "string" }
                }
            }
        },
        serverFiltering: true,
        serverSorting: true,
    });

    var detailRow = e.detailRow;
    detailRow.find(".tabstrip").kendoTabStrip({
        animation: {
            open: { effects: "fadeIn" }
        }
    });

    detailRow.find(".activity").kendoGrid({

        dataSource: dataSource,
        scrollable: false,
        sortable: true,
        columns: [
            {
                field: "XID_ACTIVIDAD_OACI",
                title: "XID_ACTIVIDAD_OACI",
                hidden: true
            }, {
                field: "XID_META_OACI",
                title: "XID_META_OACI",
                hidden: true
            }, {
                field: "ITEM",
                title: "N°",
                width: 60
            }, {
                field: "ACTIVIDAD",
                title: "ACTIVIDAD",
                flex: 1
            }, {
                field: "ENTREGABLE",
                title: "ENTREGABLE",
                flex: 1
            }, {
                field: "XFECHA_PROGRAMA",
                title: "F. PROGRAMADA",
                width: 140
            }, {
                field: "ID_EST_ACTIVIDAD_OACI",
                title: "ID_EST_ACTIVIDAD_OACI",
                hidden: true
            }, {
                field: "DESC_ESTADO",
                title: "ESTADO",
                flex: 1,
                hidden: true
            }, {
                field: "XFECHA_CUMPLE",
                title: "F. CUMPLE",
                flex: 1,
                hidden: true
            }, {
                field: "EVIDENCIA",
                title: "EVIDENCIA",
                flex: 1,
                hidden: true
            }, {
                field: "COMENTARIO",
                title: "COMENTARIO",
                flex: 1,
                hidden: true
            }, {
                field: "DESC_DIFICULTAD",
                title: "DIFICULTAD",
                flex: 1,
                hidden: true
            }, {
                field: "ID_SEGUIMIENTO",
                title: "ID_SEGUIMIENTO",
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: "<div align=center> " +
                          "# if (ID_SEGUIMIENTO == '1') {#  " +
                          " <a class='btn btn-primary btn-xs k-grid-EditarActividad' data-toggle='tooltip' data-placement='bottom' title='Editar Actividad'><span class='glyphicon glyphicon-check'></span></a> " +
                           " <a class='btn btn-danger btn-xs k-grid-EliminarActividad' data-toggle='tooltip' data-placement='bottom' title='Eliminar Actividad'><span class='glyphicon glyphicon-trash'></span></a> # } " +
                          "else{# <a class='btn btn-primary btn-xs k-grid-EditarActividad' data-toggle='tooltip' data-placement='bottom' title='Editar Actividad'><span class='glyphicon glyphicon-check'></span></a> #} #" +
                          "</div>",
                width: 90
            }
        ],
        dataBound: function (e) {
            // get the index of the UnitsInStock cell
            var columns = e.sender.columns;
            var columnIndex = this.wrapper.find(".k-grid-header [data-field=" + "ID_EST_ACTIVIDAD_OACI" + "]").index();
            //console.log(columns);
            //console.log(columnIndex);

            // iterate the table rows and apply custom row and cell styling
            var rows = e.sender.tbody.children();
            for (var j = 0; j < rows.length; j++) {
                var row = $(rows[j]);
                var dataItem = e.sender.dataItem(row);

                var estado = dataItem.get("ID_EST_ACTIVIDAD_OACI");
                //var discontinued = dataItem.get("Discontinued");

                if (estado == 1) {
                    row.addClass("enproceso");
                } else if (estado == 2) {
                    row.addClass("cumplido");
                } else if (estado == 3) {
                    row.addClass("cumplidofuera");
                }

                //var cell = row.children().eq(columnIndex);
                //cell.addClass(getUnitsInStockClass(units));

            }

        }
    });

    detailRow.find(".activity").on("click", ".k-grid-EditarActividad", function (e) {
        e.preventDefault();
        var grid = detailRow.find(".activity").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));


        var url = '/InformeOACI/ActividadDL' + '?Index=' + dataItem.XID_META_OACI + '&InActividad=' + dataItem.XID_ACTIVIDAD_OACI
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

    detailRow.find(".activity").on("click", ".k-grid-EliminarActividad", function (e) {
        e.preventDefault();
        var grid = detailRow.find(".activity").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        bootbox.confirm("<b>¿Está seguro de eliminar la actividad?</b>", function (res) {
            if (res) {

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InformeOACI/EliminarActividad',
                    type: 'POST',
                    data: JSON.stringify({ Index: dataItem.XID_ACTIVIDAD_OACI }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        //console.log(data.errores[0][1]);

                        if (!data.rpta) {
                            var ar = Object.values(data.errores);
                            bootbox.alert("<b>" + ar[0] + "</>");
                        } else {

                            $('#gridMeta').data('kendoGrid').dataSource.read();
                            $("#gridMeta").data("kendoGrid").refresh();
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

    });
}


function validaInforme() {

    $(".valError").removeClass("valError");
    var objData = [];

    var flg = true;

    if ($("#ID_MES").data("kendoComboBox").value() == null || $("#ID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }

    if ($("#FECHA_INFORME_INICIO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INFORME_INICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_INFORME_INICIO": [{ ErrorMessage: "Debe ingresar la fecha inicio del informe" }] })
        $("#FECHA_INFORME_INICIO").focus();
    }

    if ($("#FECHA_INFORME_FINAL").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INFORME_FINAL").parents("span").addClass("valError");
        objData.push({ "FECHA_INFORME_FINAL": [{ ErrorMessage: "Debe ingresar la fecha fin del informe" }] })
        $("#FECHA_INFORME_FINAL").focus();
    }

    if (flg) {
        $("#divErrorInforme").hide();
    }
    else {
        $("#divErrorInforme").html('<strong>No se puede continuar con el registro</strong><ul id="ulListaErrorInforme"></ul>');
        errorAddJS("divErrorInforme", "ulListaErrorInforme", objData)
    }

    return flg;
}

function saveGeneral() {
    bootbox.confirm("<b>Usted esta a punto de enviar su informe correspondiente al mes de " + $("#ID_MES").data("kendoComboBox").text() + "-" + $("#DESC_ANIO").val() + ". Una vez enviado el informe no podrá realizar modificaciones.</b>", function (res) {
        if (res) {

            var formData = new FormData();

            //Datos Informe
            var T_GENM_INFORME_OACI = {
                XID_INFORME_OACI: $("#XID_INFORME_OACI").val(),
                XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val(),
                XID_DIRECCION_MTC_RRHH: $("#XID_DIRECCION_MTC_RRHH").val(),
                XID_COORDINACION_TECNICA_RRHH: $("#XID_COORDINACION_TECNICA_RRHH").val(),
                ID_MES: $("#ID_MES").val(),
                FECHA_INFORME_INICIO: $("#FECHA_INFORME_INICIO").data("kendoDatePicker").value(),
                FECHA_INFORME_FINAL: $("#FECHA_INFORME_FINAL").data("kendoDatePicker").value(),
                DESC_ANIO: $("#DESC_ANIO").val(),
                DESC_DIRECCION_MTC: $("#divDireccion p").html(),
                DESC_COORDINACION: $("#divCT p").html(),
                NOMBRES: $("#divNombre p").html() + ' ' + $("#divApPaterno p").html() + ' ' + $("#divApMaterno p").html(),
                DESC_MES: $("#ID_MES").data("kendoComboBox").text(),
                ID_SEGUIMIENTO_OACI: 2

            }
            console.log(T_GENM_INFORME_OACI);

            //Grid Actividad
            var l_Actividad = [];


            var o_T_GENM_INFORME_OACI = JSON.stringify(T_GENM_INFORME_OACI);
            var lActividad = JSON.stringify(l_Actividad);

            formData.append("oInforme", o_T_GENM_INFORME_OACI);
            formData.append("lActividad", lActividad);

            var totalRecibo = document.getElementById("file_archivo").files.length;

            for (var i = 0; i < totalRecibo; i++) {
                var file = document.getElementById("file_archivo").files[i];
                formData.append("Documento_Honorario", file);
            }

            $.ajax({
                datatype: 'json',
                url: '/InformeOACI/SaveInforme',
                type: 'POST',
                contentType: false,
                processData: false,
                data: formData,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divError", "ulListaError", data.errores);
                        desbloqObject();
                    } else {

                        window.location = "/InformeOACI/BandejaDL";

                    }
                    desbloqObject();
                }
            }).fail(function (jqxhr, textStatus, error) {
                var err = textStatus + ', ' + error;
                console.log(err);
                desbloqObject();
            });
        }
    });

}

function descargarArchivo(idx) {
    console.log(idx);
    var strRuta = "/InformeOACI/DownloadArchivo?"
    strRuta += "Index=" + idx;
    window.open(strRuta);
}

function validFechasDL() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_INFORME_INICIO").data("kendoDatePicker").value() > $("#FECHA_INFORME_FINAL").data("kendoDatePicker").value()) {
        flg = false;
        $("#FECHA_INFORME_FINAL").parents("span").addClass("valError");
        objData.push({ "FECHA_INFORME_FINAL": [{ ErrorMessage: "La Fecha Fin no dene ser menor que la Fecha Inicio" }] })
    }

    if (flg) {
        $("#divErrorInforme").hide();
    }
    else {
        $("#divErrorInforme").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInforme"></ul>');
        errorAddJS("divErrorInforme", "ulListaErrorInforme", objData)
    }

    return flg;
}