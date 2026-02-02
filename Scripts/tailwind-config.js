// Scripts/tailwind-config.js
tailwind.config = {
    darkMode: "class",
    theme: {
        extend: {
            colors: {
                "primary": "#6D2932",
                "background-light": "#E8D8C4",
                "background-dark": "#211111",
                "sidebar-dark": "#561C24",
                "sidebar-hover": "#6D2932",
                "card-accent": "#C7B7A3",
                "text-cream": "#F5F5F5",
            },
            fontFamily: { "display": ["Plus Jakarta Sans", "sans-serif"] },
            borderRadius: { "DEFAULT": "1rem", "lg": "2rem", "xl": "3rem", "full": "9999px" },
        },
    },
}