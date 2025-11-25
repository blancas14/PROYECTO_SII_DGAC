$(document).ready(function () {

    

    verGrafico01();

    $(".clsYear").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        
        var selected = $(".clsYear.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtAno").val(selected);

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


    $(".clsEmpresa").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);
                
        var selected = $(".clsEmpresa.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEmpresa").val(selected);

        verGrafico01();
    });

    $(".clsInspector").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        //updateSelectedTipoOperacion();
        var selected = $(".clsInspector.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtInspector").val(selected);

        verGrafico01();
    });

    $(".clsChequeo").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        //updateSelectedPesoAeronave();
        var selected = $(".clsChequeo.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtChequeo").val(selected);

        verGrafico01();

    });

    $(".clsEvaluacion").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        //updateSelectedDepartamento();

        var selected = $(".clsEvaluacion.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEvaluacion").val(selected);

        verGrafico01();

    });

    $(".clsEstado").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        var selected = $(".clsEstado.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEstado").val(selected);

        verGrafico01();

    });

    $(".clsModelo").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        var selected = $(".clsModelo.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtModelo").val(selected);

        verGrafico01();

    });

    $(".clsInstructor").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(this).toggleClass("clicked0" + tabId);

        var selected = $(".clsInstructor.clicked0" + tabId).map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtInstructor").val(selected);

        verGrafico01();

    });

    //Select y Unselect
    $("#SelectAllAnio").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsYear").removeClass("clicked01").toggleClass("clicked0" + tabId);

        var allIds = $(".clsYear").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtAno").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllAnio").click(function () {

        $(".clsYear").removeClass("clicked01");

        var allIds = "0"

        $("#txtAno").val(allIds);
        verGrafico01();
    });

    $("#SelectAllMes").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsMes").removeClass("clicked01").toggleClass("clicked0" + tabId);


        var allIds = $(".clsMes").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtMes").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllMes").click(function () {

        $(".clsMes").removeClass("clicked01");

        var allIds = "0"

        $("#txtMes").val(allIds);
        verGrafico01();
    });


    $("#SelectAllEmpresa").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsEmpresa").removeClass("clicked01").toggleClass("clicked0" + tabId);


        var allIds = $(".clsEmpresa").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEmpresa").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllEmpresa").click(function () {

        $(".clsEmpresa").removeClass("clicked01");

        var allIds = "0"

        $("#txtEmpresa").val(allIds);
        verGrafico01();
    });
    
    $("#SelectAllInspector").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsInspector").removeClass("clicked01").toggleClass("clicked0" + tabId);

        var allIds = $(".clsInspector").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtInspector").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllInspector").click(function () {

        $(".clsInspector").removeClass("clicked01");

        var allIds = "0"

        $("#txtInspector").val(allIds);
        verGrafico01();
    });

    
    $("#SelectAllChequeo").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsChequeo").removeClass("clicked01").toggleClass("clicked0" + tabId);


        var allIds = $(".clsChequeo").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtChequeo").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllChequeo").click(function () {

        $(".clsChequeo").removeClass("clicked01");

        var allIds = "0"

        $("#txtChequeo").val(allIds);
        verGrafico01();
    });

    
    $("#SelectAllEvaluacion").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsEvaluacion").removeClass("clicked01").toggleClass("clicked0" + tabId);


        var allIds = $(".clsEvaluacion").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEvaluacion").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllEvaluacion").click(function () {

        $(".clsEvaluacion").removeClass("clicked01");

        var allIds = "0"

        $("#txtEvaluacion").val(allIds);
        verGrafico01();
    });
       

    $("#SelectAllEstado").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsEstado").removeClass("clicked01").toggleClass("clicked0" + tabId);


        var allIds = $(".clsEstado").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtEstado").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllEstado").click(function () {

        $(".clsEstado").removeClass("clicked01");

        var allIds = "0"

        $("#txtEstado").val(allIds);
        verGrafico01();
    });

    $("#SelectAllModelo").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsModelo").removeClass("clicked01").toggleClass("clicked0" + tabId);


        var allIds = $(".clsModelo").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtModelo").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllModelo").click(function () {

        $(".clsModelo").removeClass("clicked01");

        var allIds = "0"

        $("#txtModelo").val(allIds);
        verGrafico01();
    });


    $("#SelectAllInstructor").click(function () {
        var activeTab = $('.nav-tabs .active');
        var tabId = activeTab.find('a').data('id');

        $(".clsInstructor").removeClass("clicked01").toggleClass("clicked0" + tabId);


        var allIds = $(".clsInstructor").map(function () {
            return $(this).data("id");
        }).get().join(",");

        $("#txtInstructor").val(allIds);
        verGrafico01();
    });

    $("#UnselectAllInstructor").click(function () {

        $(".clsInstructor").removeClass("clicked01");

        var allIds = "0"

        $("#txtInstructor").val(allIds);
        verGrafico01();
    });

    

});



function verGrafico01() {

    var activeTab = $('.nav-tabs .active');
    var tabId = activeTab.find('a').data('id');
    //console.log(tabId);
    var Id_Ano = $.trim($("#txtAno").val());
    var Id_Mes = $.trim($("#txtMes").val());
    var Id_Persona_Juridica = $.trim($("#txtEmpresa").val());
    var Id_Persona_Natural = $.trim($("#txtInspector").val());
    var Id_Tipo_Chequeo = $.trim($("#txtChequeo").val());
    var Id_Tipo_Evaluacion = $.trim($("#txtEvaluacion").val());
    var Id_Estado = $.trim($("#txtEstado").val());
    var Id_Modelo_Aeronave = $.trim($("#txtModelo").val());
    var Id_Instructor = $.trim($("#txtInstructor").val());

    $.ajax({
        type: 'GET',
        url: '/RptIDE/Reporte_' + tabId + '?Id_Ano=' + Id_Ano + '&Id_Mes=' + Id_Mes + '&Id_Persona_Juridica=' + Id_Persona_Juridica + '&Id_Persona_Natural=' + Id_Persona_Natural + '&Id_Tipo_Chequeo=' + Id_Tipo_Chequeo + '&Id_Tipo_Evaluacion=' + Id_Tipo_Evaluacion + '&Id_Estado=' + Id_Estado + '&Id_Modelo_Aeronave=' + Id_Modelo_Aeronave + '&Id_Instructor=' + Id_Instructor,
        datatype: "html",
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            $('#divReportes_01').html('');
            $('#divReportes_0' + tabId).html(data);
            desbloqObject();
        },
        error: function (request, status, error) {
            alert('error');
            desbloqObject();
        }
    });

}