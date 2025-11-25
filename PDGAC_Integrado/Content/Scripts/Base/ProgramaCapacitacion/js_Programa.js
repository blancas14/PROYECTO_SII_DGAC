    /*******************************/
   /*grid - Cursos por categorizar*/
   /******************************/

    var checkedIds = {};
    var total = 0;
    var ajaxGrid = function () {
        var initialize = function () {
            var container = $("#div_GridCursos").html("<div></div>");
            var grid = $("div", container);

            var columnOptions = [
                {
                    field: "XID_CAPACITACION_PERSONAL",
                    hidden: true
                },
                {
                    title: "<input id='header-chb', type='checkbox', class='check-box' />",
                    width: 30,
                    template: "<input type='checkbox' id='chbTodos1' class='checkbox' />",
                    field: "XID_CAPACITACION_PERSONAL",
                    filterable: false
                },
                {
                    field: "DESC_ANIO", title: "AÑO", width: "130px",
                    filterable: {
                        cell: {
                            operator: "contains",
                            suggestionOperator: "contains"
                        }
                    }
                },
                {
                    field: "DESC_MES", title: "MES", width: "180px",
                    filterable: {
                        cell: {
                            operator: "contains",
                            suggestionOperator: "contains"
                        }
                    }
                },
                {
                    field: "DESC_ESFERA", title: "INSTRUCCIÓN", width: "150px",
                    filterable: {
                        cell: {
                            operator: "contains",
                            suggestionOperator: "contains"
                        }
                    }
                },
                {
                    field: "DESC_CURSO", title: "CURSO", width: "350px",
                    filterable: {
                        cell: {
                            operator: "contains",
                            suggestionOperator: "contains"
                        }
                    }
                },
                {
                    field: "DESC_INSTITUCION", title: "INSTITUCIÓN", width: "150px",
                    filterable: {
                        cell: {
                            operator: "contains",
                            suggestionOperator: "contains"
                        }
                    }
                },
                {
                    field: "HORAS_MINUTOS", title: "HORAS", width: "50px",
                    filterable: false
                }
            ];

            var gridOptions = {
                dataSource: {
                    transport: {
                        read: {
                            url: "/ProgramaCapacitacion/ListarCursos",
                            type: "GET",
                            data: function () {
                                return {
                                    XID_TRABAJADOR: $('#XID_TRABAJADOR').val()
                                };
                            }
                        }
                    },
                    schema: {
                        data: "DATA",
                        total: "TOTAL"
                    },
                    requestStart: function () {
                        if (!total) kendo.ui.progress(grid, true);
                    },
                    requestEnd: function () {
                        if (!total) kendo.ui.progress(grid, false);
                    },
                    serverPaging: true
                },
                columns: columnOptions,
                //selectable: 'none',
                height: "220px",
                filterable: {
                    mode: "row"
                }
            };

            grid.kendoGrid(gridOptions);
        };

        var refresh = function () {
            var grid = $("#div_GridCursos>div");

            if (grid.length < 1) {
                return;
            }

            var records = grid.data("kendoGrid").dataSource;

            total = records.total();

            records.page(1);

            checkedIds = {};

            $("#Cur_SelectXCat").html('');
            $("#btnCategorizar").prop("disabled", true);
        };

        return {
            Initialize: initialize,
            Refresh: refresh
        }
    }();
    /*******************************/
    /*grid - Cursos Categoriazados*/
    /*******************************/

    var checkedIds_Cat = {};
    var total_Cat = 0;
    var ajaxGrid_Cat = function () {
        var initialize_Cat = function () {
            var container_Cat = $("#div_GridCursosCat").html("<div></div>");
            var grid_Cat = $("div", container_Cat);

            var columnOptions_Cat = [
                {
                    field: "XID_CAPACITACION_PERSONAL",
                    hidden: true
                },
                {
                    title: "<input id='header-chbCat', type='checkbox', class='check-boxCat' />",
                    width: 30,
                    template: "<input type='checkbox' id='chbTodos1' class='checkbox_Cat' />",
                    field: "XID_CAPACITACION_PERSONAL",
                    filterable: false
                },
                {
                    title: "<div align=center><strong>...</strong></div>",
                    template: "<div align=center> " +
                              "<a class='btn btn-primary btn-xs k-grid-Detaill' data-toggle='tooltip' data-placement='bottom' title='VER DETALLE DE LA CAPACITACIÓN'><span class='glyphicon glyphicon glyphicon-eye-open'></span></a>" +
                              "</div>",
                    width: 50
                },
                {
                    field: "DESC_ANIO", title: "AÑO", width: "130px",
                    filterable: {
                        cell: {
                            operator: "contains",
                            suggestionOperator: "contains"
                        }
                    }
                },
                {
                    field: "DESC_MES", title: "MES", width: "180px",
                    filterable: {
                        cell: {
                            operator: "contains",
                            suggestionOperator: "contains"
                        }
                    }
                },
                {
                    field: "DESC_ESFERA", title: "INSTRUCCIÓN", width: "150px",
                    filterable: {
                        cell: {
                            operator: "contains",
                            suggestionOperator: "contains"
                        }
                    }
                },
                {
                    field: "DESC_CURSO", title: "CURSO", width: "350px",
                    filterable: {
                        cell: {
                            operator: "contains",
                            suggestionOperator: "contains"
                        }
                    }
                }
            ];

            var gridOptions_Cat = {
                dataSource: {
                    transport: {
                        read: {
                            url: "/ProgramaCapacitacion/ListarCursosCat",
                            type: "GET",
                            data: function () {
                                return {
                                    XID_TRABAJADOR: $('#XID_TRABAJADOR').val(),
                                    XID_CATEGORIA_CAPACITACION: $('#XCATEGORIA').val()
                                };
                            }
                        }
                    },
                    schema: {
                        data: "DATA",
                        total: "TOTAL"
                    },
                    requestStart: function () {
                        if (!total) kendo.ui.progress(grid_Cat, true);
                    },
                    requestEnd: function () {
                        if (!total) kendo.ui.progress(grid_Cat, false);
                    },
                    serverPaging: true
                },
                columns: columnOptions_Cat,
                //selectable: 'simple',
                height: "300px",
                filterable: {
                    mode: "row"
                }
            };

            grid_Cat.kendoGrid(gridOptions_Cat);
        };

        var refresh_Cat = function () {
            var grid_Cat = $("#div_GridCursosCat>div");

            if (grid_Cat.length < 1) {
                return;
            }

            var records_Cat = grid_Cat.data("kendoGrid").dataSource;

            total_Cat = records_Cat.total();

            records_Cat.page(1);

            checkedIds_Cat = {};

            $("#Cur_SelectCat").html('');
            $("#btnUnselect").prop("disabled", true);
        };

        return {
            Initialize_Cat: initialize_Cat,
            Refresh_Cat: refresh_Cat
        }
    }();


    /*INICIO GRID ESPECIALIZACION*/

    var total_Espec = 0;
    var ajaxGrid_Espec = function () {
        var initialize = function () {
            var container = $("#div_GridEspec").html("<div></div>");
            var grid = $("div", container);

            var columnOptions = [
                { field: "XID_DPROGRAMA_ESPECIALIDAD", hidden: true },
                { field: "NOMBRE_ESPECIALIDAD", width: "280px", title: "Especialidad" },
                { field: "FRECUENCIA", width: "70px", title: "Frec. <br> (Meses)", template: '<div class="text-center">#:FRECUENCIA #</div>' },
                { field: "FLG_REQUISITO", title: "Requisito", width: "70px", template: '# if (FLG_REQUISITO == true) {# <div class="text-center text-primary"><b>SI</b></div> # } else {# <div class="text-center">NO</div> #} #' },
                { field: "ID_CAPACITACION_PERSONAL", hidden: true},
                {
                    field: "XID_CAPACITACION_PERSONAL",
                    title: "<span role='button' class='fa fa-graduation-cap' title='Ultima capacitación' ></span>",
                    width: "40px",
                    template: "<div align=center> "+
                                "# if (ID_CAPACITACION_PERSONAL > 0) {#" +
                                "<a class='btn btn-primary btn-xs k-grid-LastCap' data-toggle='tooltip' data-placement='bottom' title='Ver su última Capacitación'><span class='fa fa-search'></span></a>" +
                                "# } #"+
                                "</div>",
                },
                {
                    field: "SEMAFORO", width: "40px", title: "<span role='button' class='fa fa-tachometer' title='Condición' ></span>",
                    template: "<div align=center> " +
                              '<span class="badge" style="background-color:#:SEMAFORO #">&nbsp;&nbsp;</span>'+
                              "</div>",
                },
                { field: "STR_FEC_CAPACITACION", width: "85px", title: "Ultima <br>capacitacion", template: '<div class="text-center">#:STR_FEC_CAPACITACION #</div>' },
                { field: "STR_FEC_VIGENCIA_CAPACITACION", width: "85px", title: "Vigencia", template: '<div class="text-center">#:STR_FEC_VIGENCIA_CAPACITACION #</div>' }


                
            ];

            var gridOptions = {
                dataSource: {
                    transport: {
                        read: {
                            url: "/ProgramaCapacitacion/ViewProgramaEspecialización",
                            type: "GET",
                            data: function () {
                                return {
                                    XID_TRABAJADOR: $('#XID_TRABAJADOR').val()
                                };
                            }
                        }
                    },
                    schema: {
                        data: "DATA",
                        total: "TOTAL"
                    },
                    requestStart: function () {
                        if (!total) kendo.ui.progress(grid, true);
                    },
                    requestEnd: function () {
                        if (!total) kendo.ui.progress(grid, false);
                    },
                    serverPaging: true
                },
                dataBound: function(e) {
                    var items = this._data;
                    var tableRows = $(this.table).find("tr");
                    tableRows.each(function(index) {
                        var row = $(this);
                        var Item = items[index];
                        if (Item.FLG_REQUISITO) {
                            row.addClass("tr_select");
                        }
                    });
                },
                columns: columnOptions
                
            };

            grid.kendoGrid(gridOptions);
        };

        var refresh = function () {
            var grid = $("#div_GridEspec>div");

            if (grid.length < 1) {
                return;
            }

            var records = grid.data("kendoGrid").dataSource;

            total_Espec = records.total();

            records.page(1);
        };

        return {
            Initialize: initialize,
            Refresh: refresh
        }
    }();


    /*FIN ESPECIALIZACION*/


    /*INICIO GRID ENTRENAMIENTO*/

    var total_Entre = 0;
    var ajaxGrid_Entre = function () {
        var initialize = function () {
            var container = $("#div_GridEntre").html("<div></div>");
            var grid = $("div", container);

            var columnOptions = [
                { field: "XID_CATEGORIA_CAPACITACION", hidden: true },
                { field: "DESC_CATEGORIA", width: "280px", title: "Categoria" },
                { field: "FRECUENCIA", width: "70px", title: "Frec. <br> (Meses)", template: '# if (FLG_FRECUENCIA == true) {#<div class="text-center">#:FRECUENCIA #</div># } else {# <div class="text-center">-</div> #} #' },
                { field: "FLG_FRECUENCIA", title: "Frecuente", width: "70px", template: '# if (FLG_FRECUENCIA == true) {# <div class="text-center text-primary"><b>SI</b></div> # } else {# <div class="text-center">NO</div> #} #' },
                { field: "ID_CAPACITACION_PERSONAL", hidden: true },
                { field: "ID_INSPECTOR", hidden: true },
                {
                    field: "XID_CAPACITACION_PERSONAL",
                    title: "<span role='button' class='fa fa-graduation-cap' title='Ultima capacitación' ></span>",
                    width: "40px",
                    template: "<div align=center> " +
                                "# if (ID_CAPACITACION_PERSONAL > 0) {#" +
                                "<a class='btn btn-primary btn-xs k-grid-LastCapEntrenamiento' data-toggle='tooltip' data-placement='bottom' title='Ver su última Capacitación'><span class='fa fa-search'></span></a>" +
                                "# } #" +
                                "</div>",
                },
                {
                    field: "SEMAFORO", width: "40px", title: "<span role='button' class='fa fa-tachometer' title='Condición' ></span>",
                    template: "<div align=center> " +
                              '<span class="badge" style="background-color:#:SEMAFORO #">&nbsp;&nbsp;</span>' +
                              "</div>",
                },
                { field: "STR_FEC_CAPACITACION", width: "85px", title: "Ultima <br>capacitacion", template: '<div class="text-center">#:STR_FEC_CAPACITACION #</div>' },
                { field: "STR_FEC_VIGENCIA", width: "85px", title: "Vigencia", template: '<div class="text-center">#:STR_FEC_VIGENCIA #</div>' }



            ];

            var gridOptions = {
                dataSource: {
                    transport: {
                        read: {
                            url: "/ProgramaCapacitacion/ViewProgramaEntrenamiento",
                            type: "GET",
                            data: function () {
                                return {
                                    XID_TRABAJADOR: $('#XID_TRABAJADOR').val()
                                };
                            }
                        }
                    },
                    schema: {
                        data: "DATA",
                        total: "TOTAL"
                    },
                    requestStart: function () {
                        if (!total) kendo.ui.progress(grid, true);
                    },
                    requestEnd: function () {
                        if (!total) kendo.ui.progress(grid, false);
                    },
                    serverPaging: true
                },
                dataBound: function (e) {
                    var items = this._data;
                    var tableRows = $(this.table).find("tr");
                    tableRows.each(function (index) {
                        var row = $(this);
                        var Item = items[index];
                        if (Item.FLG_FRECUENCIA && Item.ID_INSPECTOR>0) {
                            row.addClass("tr_select");
                        }
                    });
                },
                columns: columnOptions

            };

            grid.kendoGrid(gridOptions);
        };

        var refresh = function () {
            var grid = $("#div_GridEntre>div");

            if (grid.length < 1) {
                return;
            }

            var records = grid.data("kendoGrid").dataSource;

            total_Entre = records.total();

            records.page(1);
        };

        return {
            Initialize: initialize,
            Refresh: refresh
        }
    }();


    /*FIN ESPECIALIZACION*/



    $(function () {

        $("#btnCategorizar").prop("disabled", true);
        $("#btnUnselect").prop("disabled", true);

        /***********************************/
        /*initialize grid - div_GridCursos*/
        /***********************************/
        ajaxGrid.Initialize();


        var griCursos = $("#div_GridCursos>div").data("kendoGrid");
        griCursos.table.on("click", ".checkbox", selectRow);

        checkedIds = {};
        function selectRow() {

            var checked = this.checked;
            var row = $(this).closest("tr");
            var grid = $("#div_GridCursos>div").data("kendoGrid");
            var selectedItem = grid.dataItem(row);

            if (checked) {
                row.addClass("k-state-selected");
                checkedIds[selectedItem.XID_CAPACITACION_PERSONAL] = { "XID_CAPACITACION_PERSONAL": selectedItem.XID_CAPACITACION_PERSONAL };

            } else {
                delete checkedIds[selectedItem.XID_CAPACITACION_PERSONAL];
                row.removeClass("k-state-selected");
            }

            if ($("input[class='checkbox']:checked").length>0)
                $("#btnCategorizar").prop("disabled", false);
            else
                $("#btnCategorizar").prop("disabled", true);

            $("#Cur_SelectXCat").html($("input[class='checkbox']:checked").length+" Cursos seleccionados");
        }

        $('#header-chb').change(function (ev) {
            bloquoteDiv("#div_GridCursos");
            var checked = ev.target.checked;
            $('.checkbox').each(function (idx, item) {
                if (checked) {
                    if (!($(item).closest('tr').hasClass("k-state-selected"))) {
                        $(item).click();
                    }

                } else {
                    if ($(item).closest('tr').hasClass("k-state-selected")) {
                        $(item).click();
                    }

                }
            });
            desbloqDiv("#div_GridCursos");
        });


        $("#btnRepeat").on("click", function (e) {
            e.preventDefault();

            $.ajax({
                dataType: "json",
                url: "/ProgramaCapacitacion/TestConnection",
                success: function (data) {
                    ajaxGrid.Refresh();
                }
            });
        });

        /**************************************/
        /*initialize grid - div_GridCursosCat*/
        /**************************************/

        ajaxGrid_Cat.Initialize_Cat();

        var griCursos_Cat = $("#div_GridCursosCat>div").data("kendoGrid");
        griCursos_Cat.table.on("click", ".checkbox_Cat", selectRow_Cat);

        checkedIds_Cat = {};
        function selectRow_Cat() {
            $("#divErrorInfraccion").hide();

            var checked = this.checked;
            var row = $(this).closest("tr");
            var grid = $("#div_GridCursosCat>div").data("kendoGrid");
            var selectedItem = grid.dataItem(row);

            if (checked) {
                row.addClass("k-state-selected");
                checkedIds_Cat[selectedItem.XID_CAPACITACION_PERSONAL] = { "XID_CAPACITACION_PERSONAL": selectedItem.XID_CAPACITACION_PERSONAL };

            } else {
                delete checkedIds_Cat[selectedItem.XID_CAPACITACION_PERSONAL];
                row.removeClass("k-state-selected");
            }

            if ($("input[class='checkbox_Cat']:checked").length>0)
                $("#btnUnselect").prop("disabled", false);
            else
                $("#btnUnselect").prop("disabled", true);

            $("#Cur_SelectCat").html($("input[class='checkbox_Cat']:checked").length + " Cursos seleccionados");

        }

        $('#header-chbCat').change(function (ev) {
            bloquoteDiv("#div_GridCursosCat");
            var checked = ev.target.checked;
            $('.checkbox_Cat').each(function (idx, item) {
                if (checked) {
                    if (!($(item).closest('tr').hasClass("k-state-selected"))) {
                        $(item).click();
                    }

                } else {
                    if ($(item).closest('tr').hasClass("k-state-selected")) {
                        $(item).click();
                    }

                }
            });
            desbloqDiv("#div_GridCursosCat");
        })

        griCursos_Cat.table.on("click", ".k-grid-Detaill", function (e) {
            e.preventDefault();
            var row = $(this).closest("tr");
            var grid = $("#div_GridCursosCat>div").data("kendoGrid");
            var selectedItem = grid.dataItem(row);

            if (selectedItem != null) {
                var url = '/ProgramaCapacitacion/DetalleCurso?XID_CAPACITACION_PERSONAL=' + selectedItem.XID_CAPACITACION_PERSONAL;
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
                bootbox.alert("Debe seleccionar un curso");
            }

        });

        $("#btnRepeatCategoria").on("click", function (e) {
            e.preventDefault();

            $.ajax({
                dataType: "json",
                url: "/ProgramaCapacitacion/TestConnection",
                success: function (data) {
                    ajaxGrid_Cat.Refresh_Cat();
                }
            });
        });

        /***********************************/
        /*initialize Trre View*/
        /***********************************/

        CargarTreeView();

        function CargarTreeView() {
            var datasource = new kendo.data.HierarchicalDataSource({
                transport: {
                    read: {
                        url: "/CategoriaCapacitacion/ListarTree",
                        dataType: 'json',
                        cache: false
                    }
                },
                schema: {
                    model: {
                        id: 'id',
                        hasChildren: 'hasChildren',
                        children: 'items',
                        fields: {
                            text: 'text'
                        }
                    }
                }
            });

            var treeview = $("#treeview").kendoTreeView({
                dataSource: datasource,
                select: function (e) {
                    var id = $("#treeview").getKendoTreeView().dataItem(e.node).id;
                    $('#XCATEGORIA').val(id)
                    $.ajax({
                        dataType: "json",
                        url: "/ProgramaCapacitacion/TestConnection",
                        success: function (data) {
                            ajaxGrid_Cat.Refresh_Cat();
                        }
                    });
                },
                messages: {
                    loading: "Cargando..."
                }
            });

        }


        $("#btnUnselect").on("click", function () {
            var url = $(this).attr("data-url");
            
            var len = $("input[class='checkbox_Cat']:checked").length;

            if (len > 0) {
                    var url = url;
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
                bootbox.alert("Debe seleccionar primero un curso");
            }


        });

        /*Especializacion*/

        ajaxGrid_Espec.Initialize();
        var gridProgEspec = $("#div_GridEspec>div").data("kendoGrid");

        gridProgEspec.table.on("click", ".k-grid-LastCap", function (e) {
            e.preventDefault();
            var row = $(this).closest("tr");
            var grid = $("#div_GridEspec>div").data("kendoGrid");
            var selectedItem = grid.dataItem(row);

            if (selectedItem != null) {
                var url = '/ProgramaCapacitacion/DetalleCurso?XID_CAPACITACION_PERSONAL=' + selectedItem.XID_CAPACITACION_PERSONAL;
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
                bootbox.alert("Debe seleccionar un curso");
            }

        });

        $("#btnRepeatEspec").on("click", function (e) {
            e.preventDefault();

            $.ajax({
                dataType: "json",
                url: "/ProgramaCapacitacion/TestConnection",
                success: function (data) {
                    ajaxGrid_Espec.Refresh();
                }
            });
        });

        /*Entrenamiento*/

        ajaxGrid_Entre.Initialize();
        var gridEntrenamiento = $("#div_GridEntre>div").data("kendoGrid");

        
        gridEntrenamiento.table.on("click", ".k-grid-LastCapEntrenamiento", function (e) {
            e.preventDefault();
            var row = $(this).closest("tr");
            var grid = $("#div_GridEntre>div").data("kendoGrid");
            var selectedItem = grid.dataItem(row);

            if (selectedItem != null) {
                var url = '/ProgramaCapacitacion/DetalleCurso?XID_CAPACITACION_PERSONAL=' + selectedItem.XID_CAPACITACION_PERSONAL;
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
                bootbox.alert("Debe seleccionar un curso");
            }

        })

        $("#btnRepeatEntre").on("click", function (e) {
            e.preventDefault();

            $.ajax({
                dataType: "json",
                url: "/ProgramaCapacitacion/TestConnection",
                success: function (data) {
                    ajaxGrid_Entre.Refresh();
                }
            });
        });

    });

    function EventCategorizar(data) {
        var len = $("input[class='checkbox']:checked").length;
        if(len>0)
        {
            if (data != null)
            {
                var url = '/ProgramaCapacitacion/CursoEspecialidad?XID_CATEGORIA_CAPACITACION=' + data + '&XID_TRABAJADOR=' + $("#XID_TRABAJADOR").val();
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
        else {
            bootbox.alert("Debe seleccionar primero un curso");
        }
    }

    function Refresh_Grids() {
        ajaxGrid.Refresh();
        ajaxGrid_Cat.Refresh_Cat();
        ajaxGrid_Espec.Refresh();
        ajaxGrid_Entre.Refresh();
    };
