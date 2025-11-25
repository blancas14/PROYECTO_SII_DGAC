var total = 0;


var ajaxGrid = function () {
    var initialize = function () {
        var container = $("#ajaxDiv").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            {
                field: "XID_PROGRAMACION_IDE", hidden: true
            },
            {
                field: "ID_PROGRAMACION_IDE", hidden: true
            },
            {
                field: "DESC_ANIO", title: "AÑO", width: "120px",
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            },
            {
                field: "DESC_MES", title: "MES", width: "150px",
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            },
            {
                field: "DESC_TIPO_CHEQUEO", title: "TIPO CHEQUEO", width: "150px",
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            },
            {
                field: "XFECHA_PROGRAMACION", width: "150px", title: "F. PROG.",
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            },
            {
                field: "DESC_LISTA", title: "LISTA A VERIFICAR", width: "150px",
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            },
            {
                field: "NOMBRE_INSPECTOR", width: "200px", title: "IPO-TC",
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            },
            {
                field: "NOMBRE_INSTRUCTOR", width: "200px", title: "IDE - TC",
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            },
            {
                field: "ID_USUARIO_EVAL", title: "ID_USUARIO_EVAL", hidden: true
            },
            {
                field: "ID_ESTADO_PROGRAMACION", title: "ID_ESTADO_PROGRAMACION", hidden: true
            },
            {
                field: "ID_EVALUACION_COMPLEMENTARIA", title: "ID_EVALUACION_COMPLEMENTARIA", hidden: true
            },
            {
                field: "CODIGO", width: "150px", title: "CODIGO",
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            },
            {
                title: "<span title='DESCARGAR EVALUACION'></span>",
                template: "<div align=center> " +
                          "# if (ID_ESTADO_PROGRAMACION == 3) {# <a class='btn btn-default btn-xs k-grid-DescargarEval' data-toggle='tooltip' data-placement='bottom' title='DESCARGAR EVALUACIÓN' data-original-title='Descargar Documento' ><span class='fa fa-file-pdf-o fa-2x'></span></a> # } " +
                          //"else{#  #if (ID_ESTADO_PROGRAMACION == 4) {# <a class='btn btn-default btn-xs k-grid-VerMotivo' data-toggle='tooltip' data-placement='bottom' title='VER MOTIVO' data-original-title='Ver Motivo' ><span class='fa fa-search fa-2x'></span></a> #} else{# <a class='btn btn-danger btn-xs k-grid-EliminarPrograma' data-toggle='tooltip' data-placement='bottom' title='Eliminar Programación'><span class='fa fa-trash-o'></span></a> #} # #} #" +
                          "else{#  #if (ID_ESTADO_PROGRAMACION == 4) {# <a class='btn btn-default btn-xs k-grid-VerMotivo' data-toggle='tooltip' data-placement='bottom' title='VER MOTIVO' data-original-title='Ver Motivo' ><span class='fa fa-search fa-2x'></span></a> #} else{# #} # #} #" +
                          "</div>",
                width: 50
            }           
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        type: "POST",
                        url: "/EvaluacionComplementaria/ListarSolicitudEval",
                        contentType: "application/json",
                        dataType: 'json'
                    },
                    parameterMap: function (options, operation) {
                        return JSON.stringify({
                            Id_Persona_Juridica: $('#ID_PERSONA_JURIDICA').val(),
                            Id_Inspector: $('#ID_INSPECTORES').val(),
                            Id_Persona_Natural: $('#txtIdPersonaNatural').val(),
                            Id_Lista_Verificacion_Dsa: $('#ID_LISTA_VERIFICACION').val(),
                            Id_Estado_Programacion: $('#ID_ESTADO_PROGRAMACION').val(),
                            Id_Tipo_Chequeo: $('#ID_TIPO_CHEQUEOS').val(),
                            XFECHA_INICIO: $('#FECHA_INICIO').val(),
                            XFECHA_FIN: $('#FECHA_FIN').val(),
                            page: options.page,
                            pageSize: options.pageSize
                        });
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL",
                    type: 'json'
                },
                requestStart: function () {
                    if (!total) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!total) kendo.ui.progress(grid, false);
                },
                serverPaging: true,
                pageSize: 10
            },
            columns: columnOptions,
            dataBound: function (e) {
                // get the index of the UnitsInStock cell
                var columns = e.sender.columns;
                var columnIndex = this.wrapper.find(".k-grid-header [data-field=" + "ID_ESTADO_PROGRAMACION" + "]").index();
                //console.log(columns);
                //console.log(columnIndex);

                // iterate the table rows and apply custom row and cell styling
                var rows = e.sender.tbody.children();
                for (var j = 0; j < rows.length; j++) {
                    var row = $(rows[j]);
                    var dataItem = e.sender.dataItem(row);

                    var estado = dataItem.get("ID_ESTADO_PROGRAMACION");
                    //var discontinued = dataItem.get("Discontinued");

                    if (estado == 1) {
                        row.addClass("evaluacionProgramada");
                    } else if (estado == 2) {
                        row.addClass("evaluacionNoCumplida");
                    } else if (estado == 3) {
                        row.addClass("evaluacionCumplida");
                    } else if (estado == 4) {
                        row.addClass("evaluacionCancelada");
                    }

                    /*var cell = row.children().eq(columnIndex);
                    cell.addClass(getUnitsInStockClass(units));
                    */
                }

            },
            selectable: 'simple',
            scrollable: true,
            pageable: true,
            height: "400px",
            filterable: {
                mode: "row"
            }
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#ajaxDiv>div");

        if (grid.length < 1) {
            return;
        }

        var records = grid.data("kendoGrid").dataSource;

        total = records.total();

        records.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();


$(function () {

    $("#FECHA_INICIO").css("width", "100%").kendoDatePicker();
    $("#FECHA_FIN").css("width", "100%").kendoDatePicker();
      
    $("#ID_LISTA_VERIFICACION").kendoComboBox({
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

    $("#ID_INSPECTORES").kendoComboBox({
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

    $("#ID_ESTADO_PROGRAMACION").kendoComboBox({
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

    $("#ID_TIPO_CHEQUEOS").kendoComboBox({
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

    ajaxGrid.Initialize();

    $("#BusquedaEvaluacion").submit(function (e) {
        e.preventDefault();
        $.ajax({
            dataType: "json",
            url: "/EvaluacionComplementaria/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#btnVerEvaluacion").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

        if (selectedItem == null) return bootbox.alert("Seleccione una evaluación de la tabla");
        
        if (selectedItem.ID_ESTADO_PROGRAMACION == 3) return bootbox.alert("La evaluación ya se cumplió");

        var urlx = '/EvaluacionComplementaria/Evaluacion';

        var url = urlx + '?Index=' + selectedItem.XID_PROGRAMACION_IDE;
                
        window.location = url;
        
    });

    $("#btnRegEvaluacion").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        var Idx = $("#ID_USUARIO_EVAL").val();
        
        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());
                

        if (selectedItem == null) return bootbox.alert("Seleccione una evaluación de la tabla");

        if (selectedItem.ID_USUARIO_EVAL != Idx) return bootbox.alert("Solo puede visualizar las evaluaciones que registró");
                
        var urlx = '/EvaluacionComplementaria/EvaluacionComplementaria';

        var url = urlx + '?Index=' + selectedItem.XID_PROGRAMACION_IDE;
                
        window.location = url;
        
    });

    $("#btnRegProgramacion").click(function () {

        var url = '/EvaluacionComplementaria/Programacion';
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

    $("#btnEditarProgramacion").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());

        if (selectedItem == null) return bootbox.alert("Seleccione un registro de la tabla");
                
        var urlx = '/EvaluacionComplementaria/Programacion';

        var url = urlx + '?Index=' + selectedItem.XID_PROGRAMACION_IDE;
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

    $("#btnRepeat").on("click", function (e) {
        e.preventDefault();

        //$('#NOMBRE_INSPECTOR').val("");

        $.ajax({
            dataType: "json",
            url: "/EvalPracticaCT/TestConnection",
            success: function (data) {
                ajaxGrid.Refresh();
            }
        });
    });

    $("#ajaxDiv").on("click", ".k-grid-DescargarEval", function (e) {
        e.preventDefault();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {

            var strRuta = "/EvaluacionComplementaria/DownloadDocumento?"
            strRuta += "Index=" + itemData.ID_EVALUACION_COMPLEMENTARIA;
            window.open(strRuta);
        }
        //else {
        //    //bootbox.alert("Seleccione un registro!");
        //}        

    });

    $("#ajaxDiv").on("click", ".k-grid-EliminarPrograma", function (e) {
        e.preventDefault();


        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {

            var Idx = $("#ID_USUARIO_EVAL").val();

            if (itemData.ID_USUARIO_EVAL != Idx) return bootbox.alert("Solo puede eliminar las evaluaciones que registró");

            var urlx = '/EvaluacionComplementaria/BajaProgramacion';

            var url = urlx + '?Index=' + itemData.XID_PROGRAMACION_IDE;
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


    });

    $("#btnDeleteEval").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        var Idx = $("#ID_USUARIO_EVAL").val();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var selectedItem = grid.dataItem(grid.select());


        if (selectedItem == null) return bootbox.alert("Seleccione una evaluación de la tabla");
        if (selectedItem.ID_ESTADO_PROGRAMACION == 4) return bootbox.alert("La evaluación seleccionada ya se encuentra cancelada");
        if (selectedItem.ID_USUARIO_EVAL != Idx) return bootbox.alert("Solo puede eliminar las evaluaciones que registró");

        var urlx = '/EvaluacionComplementaria/BajaProgramacion';

        var url = urlx + '?Index=' + selectedItem.XID_PROGRAMACION_IDE;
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

    $("#ajaxDiv").on("click", ".k-grid-VerMotivo", function (e) {
        e.preventDefault();

        var grid = $("#ajaxDiv>div").data("kendoGrid");
        var itemData = grid.dataItem(grid.select());
        if (itemData != null) {

            var url = '/EvaluacionComplementaria/BajaProgramacion?Index=' + itemData.ID_PROGRAMACION_IDE + '&Flg=' + true;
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

    });

    $("#btnRptEvaluacion").on("click", function (e) {
        e.preventDefault();

        $("#divError").hide();

        if (validaReporte()) {

            var In_Id_Persona_Juridica = $('#ID_PERSONA_JURIDICA').val();
            var In_Id_Inspector = $('#ID_INSPECTORES').val();
            var In_Id_Persona_Natural = $('#txtIdPersonaNatural').val();
            var In_Id_Lista = $('#ID_LISTA_VERIFICACION').val();
            var In_Id_Tipo_Chequeo = $('#ID_TIPO_CHEQUEOS').val();
            var In_Id_Estado_Programacion = $('#ID_ESTADO_PROGRAMACION').val();
            var In_Fecha_Inicio = $('#FECHA_INICIO').val();
            var In_Fecha_Fin = $('#FECHA_FIN').val();

            var strRuta = "/EvaluacionComplementaria/ReporteGeneralIDE?"
            strRuta += "In_Id_Persona_Juridica=" + In_Id_Persona_Juridica;
            strRuta += "&In_Id_Inspector=" + In_Id_Inspector;
            strRuta += "&In_Id_Persona_Natural=" + In_Id_Persona_Natural;
            strRuta += "&In_Id_Lista=" + In_Id_Lista;
            strRuta += "&In_Id_Tipo_Chequeo=" + In_Id_Tipo_Chequeo;
            strRuta += "&In_Id_Estado_Programacion=" + In_Id_Estado_Programacion;
            strRuta += "&In_Fecha_Inicio=" + In_Fecha_Inicio;
            strRuta += "&In_Fecha_Fin=" + In_Fecha_Fin;

            window.open(strRuta);
       }
        
    });

    $('#NOMBRE_INSTRUCTOR').typeahead({
        source: function (query, process) {
            return $.getJSON(
                '/EvaluacionComplementaria/ListarInstructor',
                {
                    In_Criterio: query,
                    Id_Persona_Juridica: $('#ID_PERSONA_JURIDICA').val()
                },
                function (data) {
                    var dato = [];

                    var contador = data.l_Autocomplete.length;
                    console.log(contador);

                    if (contador == 0) {
                        $("#txtIdPersonaNatural").val(0);
                    } else {
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                NOMBRES: item.NOMBRES,
                                ID_PERSONA_NATURAL: item.ID_PERSONA_NATURAL
                            });
                        });
                        return process(dato);
                    }



                });
        },
        displayText: function (item) { return item.NOMBRES; },
        updater: function (item) {
            console.log(item);
            $("#txtIdPersonaNatural").val(item.ID_PERSONA_NATURAL);
            return item.NOMBRES;


        },
        callback: {
            onLeave: function (item) {

                console.log(item);
            },
            onClickAfter: function (item, event) {

                event.preventDefault();
                console.log(item);

            }
            //onMouseEnter: function (node, a, item, event) {

            //    if (item.group === "country") {
            //        $(a).append('<span class="flag-chart flag-' + item.display.replace(' ', '-').toLowerCase() + '"></span>')
            //    }

            //},
            //onMouseLeave: function (item) {

            //    $(a).find('.flag-chart').remove();

            //}
        }
    });

});

function validaReporte() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#FECHA_INICIO").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INICIO").parents("span").addClass("valError");
        objData.push({ "FECHA_INICIO": [{ ErrorMessage: "Debe ingresar una fecha de inicio valida" }] })
    }
    if ($("#FECHA_FIN").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_FIN").parents("span").addClass("valError");
        objData.push({ "FECHA_FIN": [{ ErrorMessage: "Debe ingresar una fecha de fin valida" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}