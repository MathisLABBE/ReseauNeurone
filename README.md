# Réseau de neurones codé sans bibliothèque

Pour comprendre ce qui se passe vraiment à l'intérieur d'une intelligence artificielle, j'ai programmé un réseau de neurones **de A à Z, sans aucune bibliothèque d'IA** : sa construction, son apprentissage et son affichage en direct pendant l'entraînement.

![Le réseau 1;5;5;1 pendant l'entraînement : chaque neurone affiche sa valeur, la barre de progression avance](docs/entrainement.png)

Projet personnel, réalisé seul de mars à mai 2026.

## Ce que fait l'application

- **Construire un réseau à la demande** à partir d'une ligne de texte : `1;5;5;1` donne 1 entrée, deux couches cachées de 5 neurones et 1 sortie.
- **Visualiser le réseau** : chaque neurone est dessiné avec sa valeur actuelle et relié aux neurones de la couche suivante ; le dessin se recalcule et se recentre selon la taille du réseau et de la fenêtre.
- **Entraîner le réseau** sur un jeu de données (1 000 passages sur 1 000 exemples), avec une barre de progression. Les réglages « Nombre de boucles » et « Vitesse » sont déjà dans l'interface mais pas encore reliés à l'entraînement.
- **Garder l'interface fluide** : l'entraînement est asynchrone et rend la main à l'affichage toutes les 10 boucles.

## Comment le réseau apprend

1. **Propagation avant** : les valeurs traversent le réseau couche par couche. Chaque neurone fait la somme pondérée de ses entrées, ajoute un biais, puis applique la **sigmoïde**, qui ramène le résultat entre 0 et 1.
2. **Rétropropagation** : l'écart entre la sortie obtenue et la sortie attendue est renvoyé de la sortie vers l'entrée pour corriger chaque poids et chaque biais (descente de gradient, taux d'apprentissage de 0,1).

Le jeu de test actuel est volontairement simple : apprendre au réseau à **recopier le nombre reçu**, à partir de 1 000 exemples générés aléatoirement, pour vérifier que toute la chaîne fonctionne.

## Technologies

- C# / .NET 10
- WPF : liaison de données, contrôles personnalisés (neurone, liaison, réseau), styles, traitement asynchrone
- Aucune bibliothèque d'apprentissage automatique

## Organisation du dépôt

| Dossier | Contenu |
|---|---|
| `AI_SupervisedLearning/ReseauNeuronalMetier/` | Le réseau : couches, neurones, liaisons, propagation avant, rétropropagation |
| `AI_SupervisedLearning/CreationReseauNeuronal/` | Création d'un réseau à partir de sa description texte |
| `AI_SupervisedLearning/Ressources/` | Contrôles WPF personnalisés et styles |
| `prototypes/v1-mars-2026/` | Première version, avec une structure de réseau écrite en dur, conservée pour montrer l'évolution |
| `prototypes/neuroevolution/` | Début d'une seconde approche, où les réseaux s'améliorent par **sélection et copie des meilleurs** plutôt que par calcul d'erreur (structure en tableaux et copie de réseau écrites ; sélection et mutation à venir) |

## Lancer le projet

Prérequis : Windows et le [SDK .NET 10](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/MathisLABBE/ReseauNeurone.git
cd ReseauNeurone
dotnet run --project AI_SupervisedLearning
```

Saisir une structure (par exemple `1;5;5;1`), cliquer sur **Créer le réseau neuronal**, puis sur **Lancer**.

## Avec le recul

- **Séparer le calcul de l'affichage** : chaque neurone prévient l'interface à chaque changement de valeur, soit des millions de notifications pendant l'entraînement. Des tableaux de poids pour le calcul et un rafraîchissement de l'affichage à intervalle régulier seraient bien plus efficaces (c'est la direction prise dans le prototype de neuroévolution).
- **Choisir un vrai problème de test**, comme le « OU exclusif » ou la reconnaissance de chiffres manuscrits, avec des données d'entraînement et de test séparées.
- **Mesurer** : afficher la courbe d'erreur et écrire des tests unitaires qui comparent la propagation à des valeurs calculées à la main.
- **Utiliser Git dès le premier jour** : les versions successives étaient des copies de dossiers, ce dépôt a été créé après coup.

## Polices

Les icônes utilisent les polices [Material Icons et Material Symbols](https://github.com/google/material-design-icons) de Google, distribuées sous licence Apache 2.0.

## Auteur

Mathis LABBE – étudiant en BUT Informatique en alternance · [GitHub](https://github.com/MathisLABBE) · [LinkedIn](https://www.linkedin.com/in/mathis-labbe-92518131b/)
