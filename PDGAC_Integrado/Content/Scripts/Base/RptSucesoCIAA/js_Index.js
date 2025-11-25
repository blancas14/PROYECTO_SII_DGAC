$(document).ready(function () {

    $('[data-toggle="tooltip"]').tooltip({
        container: 'body',
        boundary: 'window'
    });

    verGrafico01();
    
    $(".clsYear").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');
        
        $(this).toggleClass("clicked0" + tabId);

        //updateSelectedAnio();
        var selected = $(".clsYear.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtAnio").val(selected);

        verGrafico01();
    });

    $(".clsFaseVuelo").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        //updateSelectedFaseVuelo();
        var selected = $(".clsFaseVuelo.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtFaseVuelo").val(selected);

        verGrafico01();
    });

    $(".clsTipoOperacion").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        //updateSelectedTipoOperacion();
        var selected = $(".clsTipoOperacion.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtTipoOperacion").val(selected);

        verGrafico01();
    });

    $(".clsPesoAeronave").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        //updateSelectedPesoAeronave();
        var selected = $(".clsPesoAeronave.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtPesoAeronave").val(selected);

        verGrafico01();

    });

    $(".clsDepartamento").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        //updateSelectedDepartamento();

        var selected = $(".clsDepartamento.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtDepartamento").val(selected);

        verGrafico01();

    });

    $(".clsMes").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        var selected = $(".clsMes.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtMes").val(selected);

        verGrafico01();

    });

    $(".clsClasificacion").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        var selected = $(".clsClasificacion.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtClasificacion").val(selected);

        verGrafico01();

    });

    $(".clsCategoria").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        var selected = $(".clsCategoria.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtCategoria").val(selected);

        verGrafico01();

    });

    //Select y Unselect
    $("#SelectAllAnio").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsYear").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03").toggleClass("clicked0" + tabId);

        var allIds = $(".clsYear").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtAnio").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllAnio").click(function () {
        
        $(".clsYear").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03");

        var allIds = "0"

        $("#txtAnio").val(allIds);
        verGrafico01();
    });

    $("#SelectAllFaseVuelo").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsFaseVuelo").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03").toggleClass("clicked0" + tabId);

        
        var allIds = $(".clsFaseVuelo").map(function () {
            return $(this).data("id");
        }).get().join(",");
        $("#txtFaseVuelo").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllFaseVuelo").click(function () {
       
        $(".clsFaseVuelo").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03");

        var allIds = "0"

        $("#txtFaseVuelo").val(allIds);
        verGrafico01();
    });

    $("#SelectAllPeso").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsPesoAeronave").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03").toggleClass("clicked0" + tabId);

        var allIds = $(".clsPesoAeronave").map(function () {
            return $(this).data("id");
        }).get().join(",");
        $("#txtPesoAeronave").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllPeso").click(function () {

        $(".clsPesoAeronave").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03");

        var allIds = "0"

        $("#txtPesoAeronave").val(allIds);
        verGrafico01();
    });

    $("#SelectAllOperacion").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsTipoOperacion").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03").toggleClass("clicked0" + tabId);

        
        var allIds = $(".clsTipoOperacion").map(function () {
            return $(this).data("id");
        }).get().join(",");
        $("#txtTipoOperacion").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllOperacion").click(function () {

        $(".clsTipoOperacion").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03");

        var allIds = "0"

        $("#txtTipoOperacion").val(allIds);
        verGrafico01();
    });

    $("#SelectAllDepartamento").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsDepartamento").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03").toggleClass("clicked0" + tabId);

        
        var allIds = $(".clsDepartamento").map(function () {
            return $(this).data("id");
        }).get().join(",");
        $("#txtDepartamento").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllDepartamento").click(function () {

        $(".clsDepartamento").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03");

        var allIds = "0"

        $("#txtDepartamento").val(allIds);
        verGrafico01();
    });

    $("#SelectAllMes").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsMes").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03").toggleClass("clicked0" + tabId);

        
        var allIds = $(".clsMes").map(function () {
            return $(this).data("id");
        }).get().join(",");
        $("#txtMes").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllMes").click(function () {

        $(".clsMes").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03");

        var allIds = "0"

        $("#txtMes").val(allIds);
        verGrafico01();
    });

    $("#SelectAllClasificacion").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsClasificacion").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03").toggleClass("clicked0" + tabId);

        
        var allIds = $(".clsClasificacion").map(function () {
            return $(this).data("id");
        }).get().join(",");
        $("#txtClasificacion").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllClasificacion").click(function () {

        $(".clsClasificacion").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03");

        var allIds = "0"

        $("#txtClasificacion").val(allIds);
        verGrafico01();
    });

    $("#SelectAllCategoria").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsCategoria").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03").toggleClass("clicked0" + tabId);

        
        var allIds = $(".clsCategoria").map(function () {
            return $(this).data("id");
        }).get().join(",");
        $("#txtCategoria").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllCategoria").click(function () {

        $(".clsCategoria").removeClass("clicked01").removeClass("clicked02").removeClass("clicked03");

        var allIds = "0"

        $("#txtCategoria").val(allIds);
        verGrafico01();
    });


    $("#btnExpRpt").click(function () {

        //if (validarReporte1()) {

        var Id_Anio = $.trim($("#txtAnio").val());
        var Id_Fase_Vuelo = $.trim($("#txtFaseVuelo").val());
        var Id_Tipo_Operacion = $.trim($("#txtTipoOperacion").val());
        var Id_Peso_Aeronave = $.trim($("#txtPesoAeronave").val());
        var Id_Departamento = $.trim($("#txtDepartamento").val());
        var Id_Mes = $.trim($("#txtMes").val());
        var Id_Clasificacion = $.trim($("#txtClasificacion").val());
        var Id_Categoria = $.trim($("#txtCategoria").val());


        $.ajax({
            type: 'GET',
            url: '/RptSucesoCIAA/Reporte_1?Id_Anio=' + Id_Anio + '&Id_Fase_Vuelo=' + Id_Fase_Vuelo + '&Id_Tipo_Operacion=' + Id_Tipo_Operacion + '&Id_Peso_Aeronave=' + Id_Peso_Aeronave + '&Id_Departamento=' + Id_Departamento + '&Id_Mes=' + Id_Mes + '&Id_Clasificacion=' + Id_Clasificacion + '&Id_Categoria=' + Id_Categoria,
            datatype: "html",
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $('#divReportes').html(data);
                desbloqObject();
            },
            error: function (request, status, error) {
                alert('error');
                desbloqObject();
            }
        });

        //}

    });

    $('.nav-tabs a').click(function (e) {
        e.preventDefault();
        var tabId = $(this).data('id'); // Obtener el ID del tab
        
        $("#txtAnio").val('0');
        $("#txtFaseVuelo").val('0');
        $("#txtTipoOperacion").val('0');
        $("#txtPesoAeronave").val('0');
        $("#txtDepartamento").val('0');
        $("#txtMes").val('0');
        $("#txtClasificacion").val('0');
        $("#txtCategoria").val('0');

        /*
        var Id_Anio = $.trim($("#txtAnio").val());
        var Id_Fase_Vuelo = $.trim($("#txtFaseVuelo").val());
        var Id_Tipo_Operacion = $.trim($("#txtTipoOperacion").val());
        var Id_Peso_Aeronave = $.trim($("#txtPesoAeronave").val());
        var Id_Departamento = $.trim($("#txtDepartamento").val());
        var Id_Mes = $.trim($("#txtMes").val());
        var Id_Clasificacion = $.trim($("#txtClasificacion").val());
        var Id_Categoria = $.trim($("#txtCategoria").val());
        */
        estiloSuceso(tabId);
        

        $.ajax({
            type: 'GET',
            //url: '/RptSucesoCIAA/Reporte_' + tabId + '?Id_Anio=' + Id_Anio + '&Id_Fase_Vuelo=' + Id_Fase_Vuelo + '&Id_Tipo_Operacion=' + Id_Tipo_Operacion + '&Id_Peso_Aeronave=' + Id_Peso_Aeronave + '&Id_Departamento=' + Id_Departamento + '&Id_Mes=' + Id_Mes + '&Id_Clasificacion=' + Id_Clasificacion + '&Id_Categoria=' + Id_Categoria,
            url: '/RptSucesoCIAA/Reporte_' + tabId,
            datatype: "html",
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                $('#divReportes_01').html('');
                $('#divReportes_02').html('');
                $('#divReportes_03').html('');
                $('#divReportes_0' + tabId).html(data);
                desbloqObject();
            },
            error: function (request, status, error) {
                alert('error');
                desbloqObject();
            }
        });
        
    });
    
});

function estiloSuceso(tabId) {
    if (tabId == "1") {
        $("#SelectAllAnio").removeClass("btnColor02").removeClass("btnColor03").addClass("btnColor01");
        $("#lblAnio").removeClass("lblColor02").removeClass("lblColor03").addClass("lblColor01");
        $(".clsYear").removeClass("clicked02").removeClass("clicked03").addClass("clicked01");

        $("#SelectAllMes").removeClass("btnColor02").removeClass("btnColor03").addClass("btnColor01");
        $("#lblMes").removeClass("lblColor02").removeClass("lblColor03").addClass("lblColor01");
        $(".clsMes").removeClass("clicked02").removeClass("clicked03").addClass("clicked01");

        $("#SelectAllFaseVuelo").removeClass("btnColor02").removeClass("btnColor03").addClass("btnColor01");
        $("#lblFase").removeClass("lblColor02").removeClass("lblColor03").addClass("lblColor01");
        $(".clsFaseVuelo").removeClass("clicked02").removeClass("clicked03").addClass("clicked01");

        $("#SelectAllPeso").removeClass("btnColor02").removeClass("btnColor03").addClass("btnColor01");
        $("#lblPeso").removeClass("lblColor02").removeClass("lblColor03").addClass("lblColor01");
        $(".clsPesoAeronave").removeClass("clicked02").removeClass("clicked03").addClass("clicked01");

        $("#SelectAllClasificacion").removeClass("btnColor02").removeClass("btnColor03").addClass("btnColor01");
        $("#lblClasificacion").removeClass("lblColor02").removeClass("lblColor03").addClass("lblColor01");
        $(".clsClasificacion").removeClass("clicked02").removeClass("clicked03").addClass("clicked01");

        $("#SelectAllOperacion").removeClass("btnColor02").removeClass("btnColor03").addClass("btnColor01");
        $("#lblOperacion").removeClass("lblColor02").removeClass("lblColor03").addClass("lblColor01");
        $(".clsTipoOperacion").removeClass("clicked02").removeClass("clicked03").addClass("clicked01");

        $("#SelectAllDepartamento").removeClass("btnColor02").removeClass("btnColor03").addClass("btnColor01");
        $("#lblDepartamento").removeClass("lblColor02").removeClass("lblColor03").addClass("lblColor01");
        $(".clsDepartamento").removeClass("clicked02").removeClass("clicked03").addClass("clicked01");
        
        $("#SelectAllCategoria").removeClass("btnColor02").removeClass("btnColor03").addClass("btnColor01");
        $("#lblCategoria").removeClass("lblColor02").removeClass("lblColor03").addClass("lblColor01");
        $(".clsCategoria").removeClass("clicked02").removeClass("clicked03").addClass("clicked01");
        

        $("#divAnio").show();
        $("#divMes").hide();
        $("#divFase").show();
        $("#divPeso").show();
        $("#divClasificacion").hide();
        $("#divOperacion").show();
        $("#divDepartamento").show();
        $("#divCategoria").hide();


    } else if ((tabId == "2")) {
        $("#SelectAllAnio").removeClass("btnColor01").removeClass("btnColor03").addClass("btnColor02");
        $("#lblAnio").removeClass("lblColor01").removeClass("lblColor03").addClass("lblColor02");
        $(".clsYear").removeClass("clicked01").removeClass("clicked03").addClass("clicked02");

        $("#SelectAllMes").removeClass("btnColor01").removeClass("btnColor03").addClass("btnColor02");
        $("#lblMes").removeClass("lblColor01").removeClass("lblColor03").addClass("lblColor02");
        $(".clsMes").removeClass("clicked01").removeClass("clicked03").addClass("clicked02");

        $("#SelectAllFaseVuelo").removeClass("btnColor01").removeClass("btnColor03").addClass("btnColor02");
        $("#lblFase").removeClass("lblColor01").removeClass("lblColor03").addClass("lblColor02");
        $(".clsFaseVuelo").removeClass("clicked01").removeClass("clicked03").addClass("clicked02");

        $("#SelectAllPeso").removeClass("btnColor01").removeClass("btnColor03").addClass("btnColor02");
        $("#lblPeso").removeClass("lblColor01").removeClass("lblColor03").addClass("lblColor02");
        $(".clsPesoAeronave").removeClass("clicked01").removeClass("clicked03").addClass("clicked02");

        $("#SelectAllClasificacion").removeClass("btnColor01").removeClass("btnColor03").addClass("btnColor02");
        $("#lblClasificacion").removeClass("lblColor01").removeClass("lblColor03").addClass("lblColor02");
        $(".clsClasificacion").removeClass("clicked01").removeClass("clicked03").addClass("clicked02");

        $("#SelectAllOperacion").removeClass("btnColor01").removeClass("btnColor03").addClass("btnColor02");
        $("#lblOperacion").removeClass("lblColor01").removeClass("lblColor03").addClass("lblColor02");
        $(".clsTipoOperacion").removeClass("clicked01").removeClass("clicked03").addClass("clicked02");

        $("#SelectAllDepartamento").removeClass("btnColor01").removeClass("btnColor03").addClass("btnColor02");
        $("#lblDepartamento").removeClass("lblColor01").removeClass("lblColor03").addClass("lblColor02");
        $(".clsDepartamento").removeClass("clicked01").removeClass("clicked03").addClass("clicked02");

        $("#SelectAllCategoria").removeClass("btnColor01").removeClass("btnColor03").addClass("btnColor02");
        $("#lblCategoria").removeClass("lblColor01").removeClass("lblColor03").addClass("lblColor02");
        $(".clsCategoria").removeClass("clicked01").removeClass("clicked03").addClass("clicked02");

        $("#divAnio").show();
        $("#divMes").hide();
        $("#divFase").show();
        $("#divPeso").show();
        $("#divClasificacion").hide();
        $("#divOperacion").show();
        $("#divDepartamento").show();
        $("#divCategoria").hide();

    } else {
        $("#SelectAllAnio").removeClass("btnColor02").removeClass("btnColor01").addClass("btnColor03");
        $("#lblAnio").removeClass("lblColor02").removeClass("lblColor01").addClass("lblColor03");
        $(".clsYear").removeClass("clicked02").removeClass("clicked01").addClass("clicked03");

        $("#SelectAllMes").removeClass("btnColor02").removeClass("btnColor01").addClass("btnColor03");
        $("#lblMes").removeClass("lblColor02").removeClass("lblColor01").addClass("lblColor03");
        $(".clsMes").removeClass("clicked02").removeClass("clicked01").addClass("clicked03");

        $("#SelectAllFaseVuelo").removeClass("btnColor02").removeClass("btnColor01").addClass("btnColor03");
        $("#lblFase").removeClass("lblColor02").removeClass("lblColor01").addClass("lblColor03");
        $(".clsFaseVuelo").removeClass("clicked02").removeClass("clicked01").addClass("clicked03");

        $("#SelectAllPeso").removeClass("btnColor02").removeClass("btnColor01").addClass("btnColor03");
        $("#lblPeso").removeClass("lblColor02").removeClass("lblColor01").addClass("lblColor03");
        $(".clsPesoAeronave").removeClass("clicked02").removeClass("clicked01").addClass("clicked03");

        $("#SelectAllClasificacion").removeClass("btnColor02").removeClass("btnColor01").addClass("btnColor03");
        $("#lblClasificacion").removeClass("lblColor02").removeClass("lblColor01").addClass("lblColor03");
        $(".clsClasificacion").removeClass("clicked02").removeClass("clicked01").addClass("clicked03");

        $("#SelectAllOperacion").removeClass("btnColor02").removeClass("btnColor01").addClass("btnColor03");
        $("#lblOperacion").removeClass("lblColor02").removeClass("lblColor01").addClass("lblColor03");
        $(".clsTipoOperacion").removeClass("clicked02").removeClass("clicked01").addClass("clicked03");

        $("#SelectAllDepartamento").removeClass("btnColor02").removeClass("btnColor01").addClass("btnColor03");
        $("#lblDepartamento").removeClass("lblColor02").removeClass("lblColor01").addClass("lblColor03");
        $(".clsDepartamento").removeClass("clicked02").removeClass("clicked01").addClass("clicked03");

        $("#SelectAllCategoria").removeClass("btnColor02").removeClass("btnColor01").addClass("btnColor03");
        $("#lblCategoria").removeClass("lblColor02").removeClass("lblColor01").addClass("lblColor03");
        $(".clsCategoria").removeClass("clicked02").removeClass("clicked01").addClass("clicked03");

        $("#divAnio").show();
        $("#divMes").show();
        $("#divFase").hide();
        $("#divPeso").hide();
        $("#divClasificacion").show();
        $("#divOperacion").hide();
        $("#divDepartamento").show();
        $("#divCategoria").show();
    }
}

function verGrafico01() {
    
    var activeTab = $('.nav-tabs .active');
    var tabId = activeTab.find('a').data('id');
    //console.log(tabId);
    var Id_Anio = $.trim($("#txtAnio").val());
    var Id_Fase_Vuelo = $.trim($("#txtFaseVuelo").val());
    var Id_Tipo_Operacion = $.trim($("#txtTipoOperacion").val());
    var Id_Peso_Aeronave = $.trim($("#txtPesoAeronave").val());
    var Id_Departamento = $.trim($("#txtDepartamento").val());
    var Id_Mes = $.trim($("#txtMes").val());
    var Id_Clasificacion = $.trim($("#txtClasificacion").val());
    var Id_Categoria = $.trim($("#txtCategoria").val());

    $.ajax({
        type: 'GET',
        url: '/RptSucesoCIAA/Reporte_' + tabId + '?Id_Anio=' + Id_Anio + '&Id_Fase_Vuelo=' + Id_Fase_Vuelo + '&Id_Tipo_Operacion=' + Id_Tipo_Operacion + '&Id_Peso_Aeronave=' + Id_Peso_Aeronave + '&Id_Departamento=' + Id_Departamento + '&Id_Mes=' + Id_Mes + '&Id_Clasificacion=' + Id_Clasificacion + '&Id_Categoria=' + Id_Categoria,
        datatype: "html",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#divReportes_01').html('');
            $('#divReportes_02').html('');
            $('#divReportes_03').html('');
            $('#divReportes_0' + tabId).html(data);
            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });

}


function crearReporte(id) {

    //console.log(id);

    $.ajax({
        type: 'GET',
        url: '/RptSucesoCIAA/Reporte?Index=' + id,
        datatype: "html",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#divReporte').html(data);
            //CargarFiltros();

            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });


}
