<div align="center">

  <img src="../logo/RepositorySHVLCHCK-Logo-614x154.jpeg" alt="SHVLCHCK">

  <h1>Development Roadmap</h1>

</div>


- Modifications to the soundtrack editor is complete, and it's all "our" code now, so you can pull whatever you need into SHVLCHCK.


## Games should be portable

Games created with SHVLCHCK should be portable, and all required data should be local to the game executable.

Data should not be stored/saved in locations outside the location of the game executable (e.g., `%APPDATA%, `~/Library/*`)

When the user starts a game using SHVLCHCK, the following folders are created in the same folder as the .exe/.app if they do not already exist:

- `data/`
- `docs/`

The `data/` folder contains the following files/subfolders (to start, more to be added later):

- `data/config/*` <-- configuration files
- `data/save/*` <--save files

The `docs/` folder contains the following files/subfolders (to start, more to be added later):

- `manual.md` <-- the game manual



Aspect ratio & framing: Keep the exact square aspect ratio of SHVLCHCK-Reference.png, resizing the figure as needed to make room for text.

Border: Keep the rounded-corner black border positioned tightly along the outer edges of the image.

Typography: Use the tall, ultra-condensed all-caps sans-serif lettering with subtly rounded corners from @shvlchck_brutalist (Outdoorsy Microbrew in contrasting weights such as 700 bold and 400 regular), while overriding its default no-border, monochrome, and off-white paper constraints to fit your border and color specs—and without copying any reference words.

Figure & colors: Keep the figure's pose and linework consistent while applying the specific color updates you ask for.