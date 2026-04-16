import "flowbite";

/*
 * Toggle Dark Mode
 * Require flowbite
 * https://flowbite.com/docs/customize/dark-mode/
 */
var themeToggleDarkIcon = document.getElementById("theme-toggle-dark-icon");
var themeToggleLightIcon = document.getElementById("theme-toggle-light-icon");

// Change the icons inside the button based on previous settings
if (
  localStorage.getItem("color-theme") === "dark" ||
  (!("color-theme" in localStorage) && window.matchMedia("(prefers-color-scheme: dark)").matches)
) {
  themeToggleLightIcon.classList.remove("hidden");
} else {
  themeToggleDarkIcon.classList.remove("hidden");
}

var themeToggleBtn = document.getElementById("theme-toggle");

themeToggleBtn.addEventListener("click", function () {
  // toggle icons inside button
  themeToggleDarkIcon.classList.toggle("hidden");
  themeToggleLightIcon.classList.toggle("hidden");

  // if set via local storage previously
  if (localStorage.getItem("color-theme")) {
    if (localStorage.getItem("color-theme") === "light") {
      document.documentElement.classList.add("dark");
      localStorage.setItem("color-theme", "dark");
    } else {
      document.documentElement.classList.remove("dark");
      localStorage.setItem("color-theme", "light");
    }

    // if NOT set via local storage previously
  } else {
    if (document.documentElement.classList.contains("dark")) {
      document.documentElement.classList.remove("dark");
      localStorage.setItem("color-theme", "light");
    } else {
      document.documentElement.classList.add("dark");
      localStorage.setItem("color-theme", "dark");
    }
  }
});

/*
 * App jQuery scripts
 */
$(function () {
  // Sidepanel Menu
  $("#sidepanel-menu .has-submenu").click(function (e) {
    e.preventDefault();
    $(this).next().addClass("open");
    let submenuId = $(this).next(".submenu").attr("id");
    //console.log(submenuId);
    localStorage.activeMenu = submenuId;
  });
  $("#sidepanel-menu .menu-back").click(function (e) {
    e.preventDefault();
    $(this).closest(".submenu").removeClass("open");
    let submenuId = $(this).parents(".submenu.open").attr("id");
    localStorage.activeMenu = submenuId;
  });

  function setSidepanelMenuState() {
    if (localStorage.activeMenu != "undefined" || localStorage.activeMenu != "") {
      $("#" + localStorage.activeMenu).addClass("open");
      $("#" + localStorage.activeMenu)
        .parents(".submenu")
        .addClass("open");
      //console.log("#" + localStorage.activeMenu);
    }
    // callbackFn();
  }

  function setTabsSelector() {
    setTimeout(() => {
      const tabs = $(".tabs");
      const activeItem = tabs.find(".active");
      const activeWidth = activeItem.innerWidth();
      $(".selector").css({
        left: activeItem.position.left + "px",
        width: activeWidth + "px",
      });
    }, 2000);

    $(".tabs").on("click", "a", function (e) {
      e.preventDefault();
      $(".tabs a").removeClass("active");
      $(this).addClass("active");
      var activeWidth = $(this).innerWidth();
      var itemPos = $(this).position();
      $(".selector").css({
        left: itemPos.left + "px",
        width: activeWidth + "px",
      });
    });
  }

  setSidepanelMenuState();

  $(".date").datepicker({
    autoclose: true,
    format: "dd M yyyy",
  });
});
