FnAerodromoPistas = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_RWY = function (container, options) {
        $('<input type="text" style="width: 10;" maxlength="3" class="k-input k-textbox" name="Designador_RWY" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_BRG_GEO_MAG = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="50" class="k-input k-textbox" name="BRG_GEO_MAG" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DIMENSIONES = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="50" class="k-input k-textbox" name="DIMENSIONES" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_RESISTENCIA= function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="50" class="k-input k-textbox" name="RESISTENCIA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_COORDENADAS = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="100" class="k-input k-textbox" name="COORDENADAS" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_ELEVACION = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="100" class="k-input k-textbox" name="ELEVACION" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },

    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "RWY",
                        fields: {
                            NR_RWY: { validation: { required: true } },
                            BRG_GEO_MAG: { validation: { required: true } },
                            DIMEN_RWY: { validation: { required: true } },
                            RESIS_PCN_SFC: { validation: { required: true } },
                            COORDENADAS: { validation: { required: true } },
                            ELEVACION: { validation: { required: true } }
                        }
                    }
                }
            },
            pageable: false,
            //height: '250',
            toolbar: [{
                name: "create",
                text: "Nueva RWY"
            }],
            columns: [
                { field: "NR_RWY", title: "NR <br> RWY <br> 1", editor: base.GridTextColumn_RWY, width: 150 },
                { field: "BRG_GEO_MAG", title: "BRG GEO <br> Y MAG <br> 2", editor: base.GridTextColumn_BRG_GEO_MAG, width: 100 },
                { field: "DIMEN_RWY", title: "Dimensiones de <br> RWY (M) <br> 3", editor: base.GridTextColumn_DIMENSIONES, width: 130 },
                { field: "RESIS_PCN_SFC", title: "Resistencia (PCN) <br> y SFC <br> 4", editor: base.GridTextColumn_RESISTENCIA, width: 150 },
                { field: "COORDENADAS", title: "Coordenadas THR <br> 5", editor: base.GridTextColumn_COORDENADAS, width: 170 },
                { field: "ELEVACION", title: "Elevacion THR <br> Y máxima de <br> TDZ de RWY <br> APP presición <br>6", editor: base.GridTextColumn_ELEVACION, width: 150 },

                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: "inline"
        });
    }
};

FnAerodromoDistancia = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_RWY = function (container, options) {
        $('<input type="text" style="width: 10;" maxlength="3" class="k-input k-textbox" name="Designador_RWY" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_TORA = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="5" class="k-input k-textbox" name="TORA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_TODA = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="5" class="k-input k-textbox" name="TODA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_ASDA = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="5" class="k-input k-textbox" name="ASDA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_LDA = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="5" class="k-input k-textbox" name="LDA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_OBS = function (container, options) {
        $('<textarea maxlength="500" class="k-input k-textbox" data-bind="value: ' + options.field + '"></textarea>').appendTo(container);
    },

    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "RWY",
                        fields: {
                            RWY: {validation: { required: true } },
                            TORA: { validation: { required: true } },
                            TODA: { validation: { required: true } },
                            ASDA: { validation: { required: true } },
                            LDA: { validation: { required: true } },
                            OBSERVACIONES: { validation: { required: true } }
                        }
                    }
                }
            },
            pageable: false,
            //height: '200',
            toolbar: [{
                name: "create",
                text: "Nueva Distancia"
            }],
            columns: [
                { field: "RWY", title: "Designador RWY <br> 1", editor: base.GridTextColumn_RWY, width: 150 },
                { field: "TORA", title: "TORA (M) <br> 2", editor: base.GridTextColumn_TORA, width: 100 },
                { field: "TODA", title: "TODA (M) <br> 3", editor: base.GridTextColumn_TODA, width: 100 },
                { field: "ASDA", title: "ASDA (M) <br> 4", editor: base.GridTextColumn_ASDA, width: 100 },
                { field: "LDA", title: "LDA (M) <br> 5", editor: base.GridTextColumn_LDA, width: 100 },
                { field: "OBSERVACIONES", title: "Observaciones <br> 6", editor: base.GridTextColumn_OBS, width: 300 },

                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: "inline"
        });
    }
};


FnAerodromoRadioAyuda = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_VAR = function (container, options) {
        $('<input type="text" style="width: 10;" maxlength="50" class="k-input k-textbox" name="VAR" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_ID = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="50" class="k-input k-textbox" name="ID" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_Frecuencia = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="50" class="k-input k-textbox" name="FRECUENCIA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_Funcionamiento = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="50" class="k-input k-textbox" name="FUNCIONAMIENTO" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_Coordenadas = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="100" class="k-input k-textbox" name="COORDENADAS" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_Elevacion = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="100" class="k-input k-textbox" name="ELEVACION" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_Observacion = function (container, options) {
        $('<textarea maxlength="500" class="k-input k-textbox" data-bind="value: ' + options.field + '"></textarea>').appendTo(container);
    },

    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "ID",
                        fields: {
                            VAR: { validation: { required: true } },
                            ID: { validation: { required: true } },
                            FRECUENCIA: { validation: { required: true } },
                            HORAS_FUNC: { validation: { required: true } },
                            COORDENADAS: { validation: { required: true } },
                            ELEVACION: { validation: { required: true } },
                            OBSERVACIONES: { validation: { required: true } }
                        }
                    }
                }
            },
            pageable: false,
            //height: '250',
            toolbar: [{
                name: "create",
                text: "Nueva Radioayuda"
            }],
            columns: [
                { field: "VAR", title: "Tipo de <br> ayuda VAR <br> 1", editor: base.GridTextColumn_VAR, width: 110 },
                { field: "ID", title: "ID <br> 2", editor: base.GridTextColumn_ID, width: 70 },
                { field: "FRECUENCIA", title: "Frecuencia <br> 3", editor: base.GridTextColumn_Frecuencia, width: 130 },
                { field: "HORAS_FUNC", title: "Horas de <br> funcionamiento <br> 4", editor: base.GridTextColumn_Funcionamiento, width: 150 },
                { field: "COORDENADAS", title: "Coordenadas del <br> emplazamiento <br> de la antena <br> 5", editor: base.GridTextColumn_Coordenadas, width: 170 },
                { field: "ELEVACION", title: "Elevacion de la <br> antena transmisora <br> del DME <br> 6", editor: base.GridTextColumn_Elevacion, width: 150 },
                { field: "OBSERVACIONES", title: "Observaciones <br>7", editor: base.GridTextColumn_Observacion, width: 150 },

                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: "inline"
        });
    }
};


FnAerodromoServicios = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_Descripcion = function (container, options) {
        $('<textarea maxlength="500" class="k-input k-textbox" data-bind="value: ' + options.field + '"></textarea>').appendTo(container);
    },

    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "DESCRIPCION",
                        fields: {
                            DESCRIPCION: { validation: { required: true } }
                        }
                    }
                }
            },
            pageable: false,
            //height: '200',
            toolbar: [{
                name: "create",
                text: "Nuevo Servicio"
            }],
            columns: [
                { field: "DESCRIPCION", title: "Servicio", editor: base.GridTextColumn_Descripcion, width: 400 },
                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: "inline"
        });
    }
};

FnAerodromoAyudaVisual = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_Descripcion = function (container, options) {
        $('<textarea maxlength="500" class="k-input k-textbox" data-bind="value: ' + options.field + '"></textarea>').appendTo(container);
    },

    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "DESCRIPCION",
                        fields: {
                            DESCRIPCION: { validation: { required: true } }
                        }
                    }
                }
            },
            pageable: false,
            //height: '200',
            toolbar: [{
                name: "create",
                text: "Nueva ayuda Visual"
            }],
            columns: [
                { field: "DESCRIPCION", title: "Servicio", editor: base.GridTextColumn_Descripcion, width: 400 },
                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: "inline"
        });
    }
};

/**/
var totalayuda = 0;
var ajaxGridAyuda = function () {
    var initialize = function () {
        var container = $("#div_AyudaVisual").html("<div></div>");
        var grid = $("div", container);

        var columnOptions = [
            { field: "XID_TIPO_SERVICIO_AYUDA", title: "XID_FILE_AERODROMO", hidden: true },
            { field: "XID_AERODROMO", title: "XID_AERODROMO", hidden: true },
            { field: "NOM_ARCHIVO", title: "NOMBRE", hidden: true },
            { field: "ARCHIVO_FOTO", title: "<div style='text-align:center;'><strong>FOTO</strong></div>", width: "100px", template: '<div align="center"><img title="#:DESCRIPCION #" class="customer-Aerodromo" src="/Upload/foto_Aerodromo?img=#:NOM_ARCHIVO#" width="100%"/></div>' },
            { field: "DESCRIPCION", title: "DESCRIPCION", width: 150 },
            {
                field: "FLG_ESTADO",
                title: "VIGENTE?",
                template: "# if (FLG_ESTADO == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 70
            },
            { field: "LOGIN", title: "USUARIO <br> RESPONSABLE", width: 75 },
            { field: "STR_FEC_ACT", title: "ULTIMA <br>ACTUALIZACIÓN", width: 85 },
            {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a  data-url='/Aerodromo/AyudaVisual?XID_AERODROMO=#:XID_AERODROMO# &XID_TIPO_SERVICIO_AYUDA= #:XID_TIPO_SERVICIO_AYUDA#' class='btn btn-default btn-sm modalMTC' data-toggle='tooltip' data-placement='bottom' title='Editar'><span class='fa fa-pencil fa-x'></span> </a> " +
                            "<a target='_blank' href='/Upload/foto_Aerodromo?img=#:NOM_ARCHIVO#' class='btn btn-primary btn-sm' data-toggle='tooltip' data-placement='bottom' title='Descargar imagen'><span class='fa fa-download fa-x'></span> </a> " +
                            "</div>",
                width: 85
            }
        ];

        var gridOptions = {
            dataSource: {
                transport: {
                    read: {
                        url: "/Aerodromo/ListarAyudaVisual",
                        type: "GET",
                        data: function () {
                            return {
                                DESCRIPCION: null,
                                XID_AERODROMO: $("#XAERODROMO").val()
                            };
                        }
                    }
                },
                schema: {
                    data: "DATA",
                    total: "TOTAL"
                },
                requestStart: function () {
                    if (!totalayuda) kendo.ui.progress(grid, true);
                },
                requestEnd: function () {
                    if (!totalayuda) kendo.ui.progress(grid, false);
                },
                serverPaging: true
            },
            columns: columnOptions,
            //selectable: 'simple',
            //height: '220px',
            pageable: false
        };

        grid.kendoGrid(gridOptions);
    };

    var refresh = function () {
        var grid = $("#div_AyudaVisual>div");

        if (grid.length < 1) {
            return;
        }

        var records = grid.data("kendoGrid").dataSource;

        totalayuda = records.total();

        records.page(1);
    };

    return {
        Initialize: initialize,
        Refresh: refresh
    }
}();

/**/

FnAerodromoPlataforma = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_DES_SUPERFICIE = function (container, options) {
        $('<input type="text" style="width: 10;" maxlength="60" class="k-input k-textbox" name="DES_SUPERFICIE" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_RESISTENCIA = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="DESC_RESISTENCIA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "DES_SUPERFICIE",
                        fields: {
                            DESC_SUPERFICIE: { validation: { required: true } },
                            DESC_RESISTENCIA: { validation: { required: true } }
                        }
                    }
                }
            },
            pageable: false,
            //height: '250',
            toolbar: [{
                name: "create",
                text: "Nueva Plataforma"
            }],
            columns: [
                { field: "DESC_SUPERFICIE", title: "SUPERFICIE <br> 1", editor: base.GridTextColumn_DES_SUPERFICIE, width: 150 },
                { field: "DESC_RESISTENCIA", title: "RESISTENCIA <br> 2", editor: base.GridTextColumn_DESC_RESISTENCIA, width: 150 },
                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: "inline"
        });
    }
};

/**/
FnAerodromoRodaje = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_NR_TWY = function (container, options) {
        $('<input type="text" style="width: 10;" maxlength="60" class="k-input k-textbox" name="NR_TWY" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_ANCHURA = function (container, options) {
        $('<input type="text" style="width: 10;" maxlength="60" class="k-input k-textbox" name="DESC_ANCHURA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_SUPERFICIE = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="DESC_SUPERFICIE" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_RESISTENCIA = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="DESC_RESISTENCIA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "NR_TWY",
                        fields: {
                            NR_TWY: { validation: { required: true } },
                            DESC_ANCHURA: { validation: { required: true } },
                            DESC_SUPERFICIE: { validation: { required: true } },
                            DESC_RESISTENCIA: { validation: { required: true } }
                        }
                    }
                }
            },
            pageable: false,
            //height: '250',
            toolbar: [{
                name: "create",
                text: "Nuevo TWY"
            }],
            columns: [
                { field: "NR_TWY", title: "NR <br> TWY <br> 1", editor: base.GridTextColumn_NR_TWY, width: 150 },
                { field: "DESC_ANCHURA", title: "ANCHURA <br> 2", editor: base.GridTextColumn_DESC_ANCHURA, width: 150 },
                { field: "DESC_SUPERFICIE", title: "SUPERFICIE <br> 3", editor: base.GridTextColumn_DESC_SUPERFICIE, width: 150 },
                { field: "DESC_RESISTENCIA", title: "RESISTENCIA <br> 4", editor: base.GridTextColumn_DESC_RESISTENCIA, width: 150 },
                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: "inline"
        });
    }
};

FnAerodromoLuzAprox = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_DESC_RWY = function (container, options) {
        $('<input type="text" style="width: 10;" maxlength="60" class="k-input k-textbox" name="DESC_RWY" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_TIPO = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="DESC_TIPO" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_COLOR = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="DESC_COLOR" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_PAPI = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="DESC_PAPI" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_LEN_LGT_TDZ = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="DESC_LEN_LGT_TDZ" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_LONG_E_E = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="LONG_E_E" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_LONG_ORDE = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="LONG_ORDE" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_COLOR_WBAR = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="DESC_COLOR_WBAR" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_DESC_LEN_SWY = function (container, options) {
        $('<input type="text" style="width: 20;" maxlength="60" class="k-input k-textbox" name="DESC_LEN_SWY" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_OBSERVACION = function (container, options) {
        $('<textarea maxlength="250" class="k-input k-textbox" data-bind="value: ' + options.field + '"></textarea>').appendTo(container);
    },

    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "DESC_RWY",
                        fields: {
                            DESC_RWY: { validation: { required: true } },
                            DESC_TIPO: { validation: { required: true } },
                            DESC_COLOR: { validation: { required: true } },
                            DESC_PAPI: { validation: { required: true } },
                            DESC_LEN_LGT_TDZ: { validation: { required: true } },
                            LONG_E_E: { validation: { required: true } },
                            LONG_ORDE: { validation: { required: true } },
                            DESC_COLOR_WBAR: { validation: { required: true } },
                            DESC_LEN_SWY: { validation: { required: true } },
                            OBSERVACION: { validation: { required: true } }
                        }
                    }
                }
            },
            pageable: false,
            //height: '250',
            toolbar: [{
                name: "create",
                text: "Nueva RWY"
            }, {
                name: "Save",
                template: "<button id='btnSaveLuzAprox' class='btn btn-primary btn-sm pull-right'><span class='fa fa-check'></span> Guardar Cambios</button>"
            }, ],
            columns: [
                { field: "DESC_RWY", title: "Designador <br> RWY <br> 1", editor: base.GridTextColumn_DESC_RWY, width: 100 },
                { field: "DESC_TIPO", title: "Tipo <br> LGT <br> APCH <br> LEN <br> INTST <br> 2", editor: base.GridTextColumn_DESC_TIPO, width: 70 },
                { field: "DESC_COLOR", title: "Color <br> LGT <br> THR <br> WBAR <br> 3", editor: base.GridTextColumn_DESC_COLOR, width: 70 },
                { field: "DESC_PAPI", title: "PAPI <br> (MEHT) <br> 4", editor: base.GridTextColumn_DESC_PAPI, width: 70 },
                { field: "DESC_LEN_LGT_TDZ", title: "LEN,LGT <br> TDZ<br> 5", editor: base.GridTextColumn_DESC_LEN_LGT_TDZ, width: 85 },
                { field: "LONG_E_E", title: "Longitud. <br> espaciado,<br>color,<br>INTST <br> LGT<br> e e <br> RWY <br> 6", editor: base.GridTextColumn_LONG_E_E, width: 110 },
                { field: "LONG_ORDE", title: "Longitud. <br> espaciado,<br>color,<br>INTST <br> LGT<br> orde <br> RWY <br> 7", editor: base.GridTextColumn_LONG_ORDE, width: 110 },
                { field: "DESC_COLOR_WBAR", title: "Color WBAR <br> LGT e tremo <br> RWY <br> 8", editor: base.GridTextColumn_DESC_COLOR_WBAR, width: 110 },
                { field: "DESC_LEN_SWY", title: "LEN (M) <br> color LGT <br> SWY <br> 9", editor: base.GridTextColumn_DESC_LEN_SWY, width: 110 },
                { field: "OBSERVACION", title: "Observaciones <br>10", editor: base.GridTextColumn_OBSERVACION, width: 130 },

                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: "inline"
        });
    }
};


/*PRUEBA*/
/*
FnDatoPrueba = function () {
    var base = this;
    base.Ini = function (opts) {
        base.Controles.grid = opts.grid;
        base.Controles.data = opts.data;
    },
    base.Controles = {
        grid: null,
        data: null
    },
    base.GridTextColumn_CAMPO = function (container, options) {
        $('<input type="text" style="width: 10;" maxlength="250" class="k-input k-textbox" name="DESC_ANCHURA" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
    },
    base.GridTextColumn_OPCIONES = function (container, options) {
        //$('<input type="text" style="width: 50;" maxlength="250" class="k-input k-textbox" name="DESC_SUPERFICIE" required="required" data-bind="value: ' + options.field + '">').appendTo(container);
        $('<textarea  maxlength="250" style="width:100%;height:100px" class="k-input k-textbox" data-bind="value: ' + options.field + '"></textarea>')
            .appendTo(container)
            .kendoEditor({
                tools: [
                "insertUnorderedList",
                ]
            });


    },
    base.categoryDropDownEditor = function (container, options) {
        $('<input required name="' + options.field + '"/>')
                        .appendTo(container)
                        .kendoDropDownList({
                            autoBind: false,
                            dataTextField: "CategoryName",
                            dataValueField: "CategoryID",
                            dataSource: {
                                type: "odata",
                                transport: {
                                    read: "https://demos.telerik.com/kendo-ui/service/Northwind.svc/Categories"
                                }
                            }
                        });

    },

    base.LoadGrid = function () {
        //debugger;
        $("#" + base.Controles.grid).kendoGrid({
            dataSource: {
                data: base.Controles.data,
                schema: {
                    model: {
                        id: "CAMPO",
                        fields: {
                            CAMPO: { validation: { required: true } },
                            OPCIONES: { validation: { required: true } },
                            Category: { defaultValue: { CategoryID: 1, CategoryName: "Beverages" } },
                        }
                    }
                }
            },
            pageable: false,
            //height: '250',
            toolbar: [{
                name: "create",
                text: "Nuevo"
            }],
            columns: [
                { field: "CAMPO", title: "GRUPO <br> 1", editor: base.GridTextColumn_CAMPO, width: 150 },
                { field: "OPCIONES", title: "OPCIONES <br> 2", editor: base.GridTextColumn_OPCIONES, width: 350 ,template:"#=OPCIONES#"},
                { field: "Category", title: "Category", width: "180px", editor: base.categoryDropDownEditor, template: "#=Category.CategoryName#" },
                { command: [{ name: "edit", text: { edit: "Editar", update: "Actualizar", cancel: "Eliminar" } }, { name: "destroy", text: "Eliminar" }], title: "&nbsp;", width: 220 }],
            editable: "inline"
        });
    }
};
*/