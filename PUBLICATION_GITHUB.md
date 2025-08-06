# Commandes Git pour publier sur GitHub

Une fois que vous avez créé le repository sur GitHub (https://github.com), exécutez ces commandes :

## 1. Ajouter le remote GitHub
```bash
git remote add origin https://github.com/VOTRE_USERNAME/TemplateAdsAvalonia.git
```

## 2. Renommer la branche principale (optionnel)
```bash
git branch -M main
```

## 3. Pousser le code vers GitHub
```bash
git push -u origin main
```

## Alternatives avec SSH (si configuré)
```bash
git remote add origin git@github.com:VOTRE_USERNAME/TemplateAdsAvalonia.git
git push -u origin main
```

## Commandes utiles pour plus tard

### Ajouter des modifications
```bash
git add .
git commit -m "Description des modifications"
git push
```

### Vérifier le statut
```bash
git status
git log --oneline
```

### Voir les remotes configurés
```bash
git remote -v
```

## Notes importantes

- Remplacez `VOTRE_USERNAME` par votre nom d'utilisateur GitHub
- Le repository doit être créé sur GitHub avant d'ajouter le remote
- La première fois, utilisez `-u` pour définir le remote par défaut
- Ensuite, un simple `git push` suffira

## État actuel

✅ Repository Git initialisé localement
✅ Fichiers ajoutés et committés
✅ Prêt pour publication sur GitHub

Il ne reste plus qu'à créer le repository sur GitHub et exécuter les commandes ci-dessus !
